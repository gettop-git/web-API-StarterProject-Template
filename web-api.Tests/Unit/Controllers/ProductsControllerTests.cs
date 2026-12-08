using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class ProductsControllerTests
{
    private readonly Mock<IProductsService> _productsService = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController(_productsService.Object, TestMapper.Create());
    }

    private static Product CreateProduct(int id, string name, string categoryName) => new()
    {
        Id = id,
        ProductName = name,
        Price = 10m * id,
        Description = $"{name} description",
        ImageName = $"{name}.png",
        Category = new Category { Id = id, CategoryName = categoryName }
    };

    [Fact]
    public async Task Get_ReturnsOkWithProductDTOs()
    {
        _productsService
            .Setup(s => s.GetAllProducts(null, null, null, null, It.IsAny<int[]>(), 1, 8))
            .ReturnsAsync(new List<Product> { CreateProduct(1, "Ball", "Toys"), CreateProduct(2, "Novel", "Books") });

        var response = await _controller.Get(null, null, null, null, Array.Empty<int>());

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value);
        Assert.Equal(new[] { "Toys", "Books" }, products.Select(p => p.CategoryName));
    }

    [Fact]
    public async Task Get_WithFilters_PassesFiltersToService()
    {
        int[] categoriesId = { 1, 2 };
        _productsService
            .Setup(s => s.GetAllProducts("ball", 10, 50, "red", categoriesId, 2, 4))
            .ReturnsAsync(new List<Product>());

        await _controller.Get("ball", 10, 50, "red", categoriesId, 2, 4);

        _productsService.Verify(s => s.GetAllProducts("ball", 10, 50, "red", categoriesId, 2, 4), Times.Once);
    }

    [Fact]
    public async Task Get_NoProducts_ReturnsOkWithEmptyList()
    {
        _productsService
            .Setup(s => s.GetAllProducts(null, null, null, null, It.IsAny<int[]>(), 1, 8))
            .ReturnsAsync(new List<Product>());

        var response = await _controller.Get(null, null, null, null, Array.Empty<int>());

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value));
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkWithProductDTO()
    {
        _productsService.Setup(s => s.GetProduct(3)).ReturnsAsync(CreateProduct(3, "Ball", "Toys"));

        var response = await _controller.Get(3);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var product = Assert.IsType<ProductDTO>(ok.Value);
        Assert.Equal("Toys", product.CategoryName);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNotFound()
    {
        _productsService.Setup(s => s.GetProduct(99)).ReturnsAsync((Product)null!);

        var response = await _controller.Get(99);

        Assert.IsType<NotFoundResult>(response.Result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetById_ZeroOrNegativeId_ReturnsNotFound(int id)
    {
        _productsService.Setup(s => s.GetProduct(id)).ReturnsAsync((Product)null!);

        var response = await _controller.Get(id);

        Assert.IsType<NotFoundResult>(response.Result);
    }
}
