using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Repositories;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class UserIntegrationTests : IntegrationTestBase
{
    private const string StrongPassword = "Gx7!pLq9#vR2zT";
    private readonly UsersController _controller;

    public UserIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["password"] = "3" })
            .Build();
        var userService = new UserService(new UserRepository(_context));
        _controller = new UsersController(userService, configuration, NullLogger<UsersController>.Instance, TestMapper.Create());
    }

    private async Task<User> SeedUserAsync()
    {
        var user = new User { Email = "dana@test.com", Password = StrongPassword, FirstName = "Dana", LastName = "Levi" };
        await SaveSeedAsync(user);
        return user;
    }

    [Fact]
    public async Task Post_StrongPassword_SavesUserToDatabase()
    {
        var response = await _controller.Post(new UserDTORequest("dana@test.com", StrongPassword, "Dana", "Levi"));

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var id = Assert.IsType<UserDTOResponse>(created.Value).Id;
        _context.ChangeTracker.Clear();
        var saved = await _context.Users.FindAsync(id);
        Assert.NotNull(saved);
        Assert.Equal("dana@test.com", saved.Email);
    }

    [Fact]
    public async Task Post_WeakPassword_DoesNotSaveUser()
    {
        var response = await _controller.Post(new UserDTORequest("dana@test.com", "123", "Dana", "Levi"));

        Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.False(await _context.Users.AnyAsync());
    }

    [Fact]
    public async Task Post_EmailLongerThan50Chars_ReturnsBadRequest()
    {
        var longEmail = new string('a', 45) + "@test.com";

        var response = await _controller.Post(new UserDTORequest(longEmail, StrongPassword, "Dana", "Levi"));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsUserFromDatabase()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Get(user.Id);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new UserDTOResponse(user.Id, "dana@test.com", "Dana", "Levi"), ok.Value);
    }

    [Fact]
    public async Task Get_MissingId_ReturnsNoContent()
    {
        var response = await _controller.Get(999999);

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsOkWithUser()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Login(new LogInUserDTO("dana@test.com", StrongPassword));

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(user.Id, Assert.IsType<UserDTOResponse>(ok.Value).Id);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNoContent()
    {
        await SeedUserAsync();

        var response = await _controller.Login(new LogInUserDTO("dana@test.com", "wrong"));

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsNoContent()
    {
        await SeedUserAsync();

        var response = await _controller.Login(new LogInUserDTO("nobody@test.com", StrongPassword));

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Login_PasswordInDifferentCase_DoesNotLogIn()
    {
        await SeedUserAsync();

        var response = await _controller.Login(new LogInUserDTO("dana@test.com", StrongPassword.ToLower()));

        Assert.IsNotType<OkObjectResult>(response.Result);
    }

    [Fact]
    public async Task Put_ExistingId_SavesChanges()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Put(user.Id, new UserDTORequest("dana@test.com", StrongPassword, "Rina", "Levi"));

        Assert.IsType<OkObjectResult>(response.Result);
        _context.ChangeTracker.Clear();
        var saved = await _context.Users.FindAsync(user.Id);
        Assert.Equal("Rina", saved!.FirstName);
    }

    [Fact]
    public async Task Put_MissingId_ReturnsNoContent()
    {
        var response = await _controller.Put(999999, new UserDTORequest("dana@test.com", StrongPassword, "Dana", "Levi"));

        Assert.IsType<NoContentResult>(response.Result);
    }
}
