using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class CategoriesControllerTests
{
    private readonly Mock<ICategoriesService> _categoriesService = new();
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _controller = new CategoriesController(_categoriesService.Object, TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsOkWithCategoryDTOs()
    {
        _categoriesService.Setup(s => s.GetAllCategories()).ReturnsAsync(new List<Category>
        {
            new() { Id = 1, CategoryName = "Toys" },
            new() { Id = 2, CategoryName = "Books" }
        });

        var response = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
        Assert.Equal(new[] { new CategoryDTO("Toys", 1), new CategoryDTO("Books", 2) }, categories);
    }

    [Fact]
    public async Task Get_NoCategories_ReturnsOkWithEmptyList()
    {
        _categoriesService.Setup(s => s.GetAllCategories()).ReturnsAsync(new List<Category>());

        var response = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
    }
}
