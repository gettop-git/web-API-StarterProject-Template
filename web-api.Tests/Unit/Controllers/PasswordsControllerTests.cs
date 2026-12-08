using Microsoft.AspNetCore.Mvc;
using Moq;
using Repositories;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class PasswordsControllerTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void Post_ReturnsOkWithServiceScore(int score)
    {
        var userService = new Mock<IUserService>();
        userService.Setup(s => s.CheckPassword("any password")).Returns(score);
        var controller = new PasswordsController(userService.Object, TestMapper.Create());

        var result = controller.Post("any password");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(score, ok.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Post_EmptyPassword_ReturnsZero(string? password)
    {
        var realUserService = new UserService(new Mock<IUserRepository>().Object);
        var controller = new PasswordsController(realUserService, TestMapper.Create());

        var result = controller.Post(password!);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(0, ok.Value);
    }
}
