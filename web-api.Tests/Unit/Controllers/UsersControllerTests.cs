using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class UsersControllerTests
{
    private const int StrongScore = 4;
    private const int WeakScore = 1;
    private const string StrongPassword = "Gx7!pLq9#vR2zT";

    private readonly Mock<IUserService> _userService = new();

    private UsersController CreateController(string? minimumPasswordScore = "3")
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["password"] = minimumPasswordScore })
            .Build();
        return new UsersController(_userService.Object, configuration, NullLogger<UsersController>.Instance, TestMapper.Create());
    }

    private static User CreateUser(int id = 7) =>
        new() { Id = id, Email = "dana@test.com", Password = StrongPassword, FirstName = "Dana", LastName = "Levi" };

    private static UserDTORequest CreateRequest(string password = StrongPassword) =>
        new("dana@test.com", password, "Dana", "Levi");

    private void SetPasswordScore(int score) =>
        _userService.Setup(s => s.CheckPassword(It.IsAny<string>())).Returns(score);

    [Fact]
    public async Task Get_ExistingId_ReturnsOkWithUserDTOResponse()
    {
        _userService.Setup(s => s.GetUserById(7)).ReturnsAsync(CreateUser());

        var response = await CreateController().Get(7);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new UserDTOResponse(7, "dana@test.com", "Dana", "Levi"), ok.Value);
    }

    [Fact]
    public async Task Get_MissingId_ReturnsNoContent()
    {
        _userService.Setup(s => s.GetUserById(99)).ReturnsAsync((User)null!);

        var response = await CreateController().Get(99);

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Get_ZeroOrNegativeId_ReturnsNoContent(int id)
    {
        _userService.Setup(s => s.GetUserById(id)).ReturnsAsync((User)null!);

        var response = await CreateController().Get(id);

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Post_StrongPassword_ReturnsCreatedAtGet()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser(7));

        var response = await CreateController().Post(CreateRequest());

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal("Get", created.ActionName);
        Assert.Equal(7, created.RouteValues!["id"]);
        Assert.IsType<UserDTOResponse>(created.Value);
    }

    [Fact]
    public async Task Post_StrongPassword_PassesMappedUserToService()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser());

        await CreateController().Post(CreateRequest());

        _userService.Verify(s => s.AddUser(It.Is<User>(u =>
            u.Email == "dana@test.com" && u.Password == StrongPassword && u.FirstName == "Dana" && u.LastName == "Levi")), Times.Once);
    }

    [Fact]
    public async Task Post_WeakPassword_ReturnsBadRequest()
    {
        SetPasswordScore(WeakScore);

        var response = await CreateController().Post(CreateRequest("123"));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Post_WeakPassword_DoesNotAddUser()
    {
        SetPasswordScore(WeakScore);

        await CreateController().Post(CreateRequest("123"));

        _userService.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Post_ScoreEqualToConfiguredMinimum_ReturnsCreated()
    {
        SetPasswordScore(3);
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser());

        var response = await CreateController(minimumPasswordScore: "3").Post(CreateRequest());

        Assert.IsType<CreatedAtActionResult>(response.Result);
    }

    [Fact]
    public async Task Post_ScoreBelowConfiguredMinimum_ReturnsBadRequest()
    {
        SetPasswordScore(3);

        var response = await CreateController(minimumPasswordScore: "4").Post(CreateRequest());

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Post_NoPasswordSetting_UsesMinimumOf3()
    {
        SetPasswordScore(2);

        var response = await CreateController(minimumPasswordScore: null).Post(CreateRequest());

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync((User)null!);

        var response = await CreateController().Post(CreateRequest());

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsOkWithUserDTOResponse()
    {
        _userService.Setup(s => s.UserLogIn(It.IsAny<Userin>())).ReturnsAsync(CreateUser(7));

        var response = await CreateController().Login(new LogInUserDTO("dana@test.com", StrongPassword));

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new UserDTOResponse(7, "dana@test.com", "Dana", "Levi"), ok.Value);
    }

    [Fact]
    public async Task Login_CorrectCredentials_PassesEmailAndPasswordToService()
    {
        _userService.Setup(s => s.UserLogIn(It.IsAny<Userin>())).ReturnsAsync(CreateUser());

        await CreateController().Login(new LogInUserDTO("dana@test.com", StrongPassword));

        _userService.Verify(s => s.UserLogIn(It.Is<Userin>(u =>
            u.Email == "dana@test.com" && u.Password == StrongPassword)), Times.Once);
    }

    [Fact]
    public async Task Login_WrongCredentials_ReturnsNoContent()
    {
        _userService.Setup(s => s.UserLogIn(It.IsAny<Userin>())).ReturnsAsync((User)null!);

        var response = await CreateController().Login(new LogInUserDTO("dana@test.com", "wrong"));

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Put_StrongPassword_ReturnsOkWithUpdatedUser()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.UpdateUserById(5, It.IsAny<User>())).ReturnsAsync(CreateUser(5));

        var response = await CreateController().Put(5, CreateRequest());

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(5, Assert.IsType<UserDTOResponse>(ok.Value).Id);
    }

    [Fact]
    public async Task Put_StrongPassword_PassesIdToService()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.UpdateUserById(5, It.IsAny<User>())).ReturnsAsync(CreateUser(5));

        await CreateController().Put(5, CreateRequest());

        _userService.Verify(s => s.UpdateUserById(5, It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Put_WeakPassword_ReturnsBadRequest()
    {
        SetPasswordScore(WeakScore);

        var response = await CreateController().Put(5, CreateRequest("123"));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Put_WeakPassword_DoesNotUpdateUser()
    {
        SetPasswordScore(WeakScore);

        await CreateController().Put(5, CreateRequest("123"));

        _userService.Verify(s => s.UpdateUserById(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Put_ScoreBelowConfiguredMinimum_ReturnsBadRequest()
    {
        SetPasswordScore(3);
        _userService.Setup(s => s.UpdateUserById(5, It.IsAny<User>())).ReturnsAsync(CreateUser(5));

        var response = await CreateController(minimumPasswordScore: "4").Put(5, CreateRequest());

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Put_MissingId_ReturnsNoContent()
    {
        SetPasswordScore(StrongScore);
        _userService.Setup(s => s.UpdateUserById(99, It.IsAny<User>())).ReturnsAsync((User)null!);

        var response = await CreateController().Put(99, CreateRequest());

        Assert.IsType<NoContentResult>(response.Result);
    }
}
