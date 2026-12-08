using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repositories;
using Services;

namespace web_api.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userService = new UserService(_userRepository.Object);
    }

    [Fact]
    public async Task GetUserById_ExistingId_ReturnsUser()
    {
        var user = new User { Id = 1, Email = "dana@test.com" };
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        var result = await _userService.GetUserById(1);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task GetUserById_MissingId_ReturnsNull()
    {
        _userRepository.Setup(r => r.GetUserById(99)).ReturnsAsync((User)null!);

        var result = await _userService.GetUserById(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_ValidUser_ReturnsSavedUser()
    {
        var newUser = new User { Email = "dana@test.com" };
        var savedUser = new User { Id = 5, Email = "dana@test.com" };
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(savedUser);

        var result = await _userService.AddUser(newUser);

        Assert.Equal(5, result.Id);
    }

    [Fact]
    public async Task UserLogIn_CorrectCredentials_ReturnsUser()
    {
        var credentials = new Userin { Email = "dana@test.com", Password = "Gx7!pLq9#vR2zT" };
        var user = new User { Id = 1, Email = "dana@test.com" };
        _userRepository.Setup(r => r.FindUserByNameAndPassword(credentials)).ReturnsAsync(user);

        var result = await _userService.UserLogIn(credentials);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task UserLogIn_WrongCredentials_ReturnsNull()
    {
        var credentials = new Userin { Email = "dana@test.com", Password = "wrong" };
        _userRepository.Setup(r => r.FindUserByNameAndPassword(credentials)).ReturnsAsync((User)null!);

        var result = await _userService.UserLogIn(credentials);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUserById_ValidUser_ReturnsUpdatedUser()
    {
        var user = new User { FirstName = "Dana" };
        var updatedUser = new User { Id = 3, FirstName = "Dana" };
        _userRepository.Setup(r => r.UserExists(3)).ReturnsAsync(true);
        _userRepository.Setup(r => r.UpdateUserById(3, user)).ReturnsAsync(updatedUser);

        var result = await _userService.UpdateUserById(3, user);

        Assert.Same(updatedUser, result);
    }

    [Fact]
    public async Task UpdateUserById_MissingId_ReturnsNullAndDoesNotUpdate()
    {
        _userRepository.Setup(r => r.UserExists(99)).ReturnsAsync(false);

        var result = await _userService.UpdateUserById(99, new User { FirstName = "Dana" });

        Assert.Null(result);
        _userRepository.Verify(r => r.UpdateUserById(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task AddUser_EmailLongerThan50Chars_ReturnsNullAndDoesNotSave()
    {
        var newUser = new User { Email = new string('a', 45) + "@test.com", FirstName = "Dana", LastName = "Levi", Password = "x" };

        var result = await _userService.AddUser(newUser);

        Assert.Null(result);
        _userRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task AddUser_EmailExactly50Chars_IsSaved()
    {
        var newUser = new User { Email = new string('a', 41) + "@test.com", FirstName = "Dana", LastName = "Levi", Password = "x" };
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(newUser);

        var result = await _userService.AddUser(newUser);

        Assert.Same(newUser, result);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("qwerty")]
    [InlineData("aaaaaa")]
    public void CheckPassword_WeakPassword_ReturnsLowScore(string password)
    {
        var score = _userService.CheckPassword(password);

        Assert.True(score < 3);
    }

    [Theory]
    [InlineData("Gx7!pLq9#vR2zT")]
    [InlineData("T9#mq!Lz2@Wv8x")]
    public void CheckPassword_StrongPassword_ReturnsHighScore(string password)
    {
        var score = _userService.CheckPassword(password);

        Assert.True(score >= 3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetUserById_ZeroOrNegativeId_ReturnsNull(int id)
    {
        _userRepository.Setup(r => r.GetUserById(id)).ReturnsAsync((User)null!);

        var result = await _userService.GetUserById(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var newUser = new User { Email = "dana@test.com" };
        _userRepository.Setup(r => r.AddUser(newUser)).ThrowsAsync(new DbUpdateException("Save failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _userService.AddUser(newUser));
    }

    [Fact]
    public void CheckPassword_EmptyPassword_ReturnsZero()
    {
        var score = _userService.CheckPassword("");

        Assert.Equal(0, score);
    }

    [Fact]
    public void CheckPassword_NullPassword_ReturnsZero()
    {
        var score = _userService.CheckPassword(null!);

        Assert.Equal(0, score);
    }

    [Fact]
    public void CheckPassword_OnlySpaces_ReturnsLowScore()
    {
        var score = _userService.CheckPassword("        ");

        Assert.True(score < 3);
    }

    [Theory]
    [InlineData("שלוםעולם")]
    [InlineData("סיסמה123")]
    public void CheckPassword_HebrewPassword_ReturnsScoreBetween0And4(string password)
    {
        var score = _userService.CheckPassword(password);

        Assert.InRange(score, 0, 4);
    }

    [Fact]
    public void CheckPassword_VeryLongPassword_ReturnsScoreBetween0And4()
    {
        var password = string.Concat(Enumerable.Repeat("Gx7!pLq9#v", 20));

        var score = _userService.CheckPassword(password);

        Assert.InRange(score, 0, 4);
    }
}
