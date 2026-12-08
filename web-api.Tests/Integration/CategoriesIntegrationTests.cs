using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class CategoriesIntegrationTests : IntegrationTestBase
{
    private readonly CategoriesController _controller;

    public CategoriesIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var categoriesService = new CategoriesService(new CategoriesRepository(_context));
        _controller = new CategoriesController(categoriesService, TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsSavedCategories()
    {
        await SaveSeedAsync(new Category { CategoryName = "Toys" }, new Category { CategoryName = "Books" });

        var response = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var names = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value).Select(c => c.CategoryName);
        Assert.Equal(new[] { "Books", "Toys" }, names.OrderBy(n => n));
    }

    [Fact]
    public async Task Get_EmptyTable_ReturnsEmptyList()
    {
        var response = await _controller.Get();

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
    }
}
