using Entities;
using Moq;
using Repositories;
using Services;

namespace web_api.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class ProductsServiceTests
{
    private readonly Mock<IProductsRepository> _productsRepository = new();
    private readonly ProductsService _productsService;

    public ProductsServiceTests()
    {
        _productsService = new ProductsService(_productsRepository.Object);
    }

    [Fact]
    public async Task GetAllProducts_WithFilters_PassesFiltersToRepository()
    {
        int[] categoriesId = { 1, 2 };
        _productsRepository
            .Setup(r => r.GetAllProducts("ball", 10, 50, "red", categoriesId, 2, 4))
            .ReturnsAsync(new List<Product>());

        await _productsService.GetAllProducts("ball", 10, 50, "red", categoriesId, 2, 4);

        _productsRepository.Verify(r => r.GetAllProducts("ball", 10, 50, "red", categoriesId, 2, 4), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_ReturnsRepositoryResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Ball" },
            new() { Id = 2, ProductName = "Book" },
            new() { Id = 3, ProductName = "Doll" }
        };
        _productsRepository
            .Setup(r => r.GetAllProducts(null, null, null, null, It.IsAny<int[]>(), 1, 8))
            .ReturnsAsync(products);

        var result = await _productsService.GetAllProducts(null, null, null, null, Array.Empty<int>(), 1, 8);

        Assert.Same(products, result);
    }

    [Fact]
    public async Task GetProduct_ExistingId_ReturnsProduct()
    {
        var product = new Product { Id = 2, ProductName = "Book" };
        _productsRepository.Setup(r => r.GetProduct(2)).ReturnsAsync(product);

        var result = await _productsService.GetProduct(2);

        Assert.Same(product, result);
    }

    [Fact]
    public async Task GetProduct_MissingId_ReturnsNull()
    {
        _productsRepository.Setup(r => r.GetProduct(99)).ReturnsAsync((Product)null!);

        var result = await _productsService.GetProduct(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllProducts_NullCategories_PassesNullToRepository()
    {
        _productsRepository
            .Setup(r => r.GetAllProducts(null, null, null, null, null, 1, 8))
            .ReturnsAsync(new List<Product>());

        await _productsService.GetAllProducts(null, null, null, null, null, 1, 8);

        _productsRepository.Verify(r => r.GetAllProducts(null, null, null, null, null, 1, 8), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_MinPriceAboveMaxPrice_PassesValuesAsIs()
    {
        _productsRepository
            .Setup(r => r.GetAllProducts(null, 100, 10, null, It.IsAny<int[]>(), 1, 8))
            .ReturnsAsync(new List<Product>());

        var result = await _productsService.GetAllProducts(null, 100, 10, null, Array.Empty<int>(), 1, 8);

        Assert.Empty(result);
        _productsRepository.Verify(r => r.GetAllProducts(null, 100, 10, null, It.IsAny<int[]>(), 1, 8), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_RepositoryReturnsEmpty_ReturnsEmpty()
    {
        _productsRepository
            .Setup(r => r.GetAllProducts("zzz", null, null, null, It.IsAny<int[]>(), 1, 8))
            .ReturnsAsync(new List<Product>());

        var result = await _productsService.GetAllProducts("zzz", null, null, null, Array.Empty<int>(), 1, 8);

        Assert.Empty(result);
    }
}
