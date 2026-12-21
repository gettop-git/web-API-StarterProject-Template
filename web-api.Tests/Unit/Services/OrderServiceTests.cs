using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repositories;
using Services;

namespace web_api.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class OrderServiceTests
{
    private const int ExistingUserId = 1;
    private const int ExistingProductId = 4;
    private const int ExistingProductPrice = 100;

    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IProductsRepository> _productsRepository = new();
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _userRepository.Setup(r => r.UserExists(It.IsAny<int>())).ReturnsAsync(false);
        _userRepository.Setup(r => r.UserExists(ExistingUserId)).ReturnsAsync(true);
        _productsRepository
            .Setup(r => r.GetProductPrices(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new Dictionary<int, decimal> { [ExistingProductId] = ExistingProductPrice });
        _orderService = new OrderService(_orderRepository.Object, _userRepository.Object, _productsRepository.Object);
    }

    private static Order CreateOrder(int userId = ExistingUserId, params int[] productIds) => new()
    {
        UserId = userId,
        TotalSum = ExistingProductPrice,
        OrderItems = productIds.Select(id => new OrderItem { ProductId = id, Quantity = 1 }).ToList()
    };

    [Fact]
    public async Task AddOrder_ValidOrder_ReturnsSavedOrder()
    {
        var newOrder = CreateOrder(ExistingUserId, ExistingProductId);
        var savedOrder = new Order { Id = 10, TotalSum = 100 };
        _orderRepository.Setup(r => r.AddOrder(newOrder)).ReturnsAsync(savedOrder);

        var result = await _orderService.AddOrder(newOrder);

        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task AddOrder_WithoutItems_ReturnsNullAndDoesNotSave()
    {
        var newOrder = CreateOrder(ExistingUserId);

        var result = await _orderService.AddOrder(newOrder);

        Assert.Null(result);
        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_UnknownUser_ReturnsNullAndDoesNotSave()
    {
        var newOrder = CreateOrder(999, ExistingProductId);

        var result = await _orderService.AddOrder(newOrder);

        Assert.Null(result);
        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_UnknownProduct_ReturnsNullAndDoesNotSave()
    {
        var newOrder = CreateOrder(ExistingUserId, ExistingProductId, 999);

        var result = await _orderService.AddOrder(newOrder);

        Assert.Null(result);
        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_TotalSumDoesNotMatchPrices_ThrowsAndDoesNotSave()
    {
        var newOrder = CreateOrder(ExistingUserId, ExistingProductId);
        newOrder.TotalSum = 1;

        await Assert.ThrowsAsync<OrderTotalMismatchException>(() => _orderService.AddOrder(newOrder));

        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AddOrder_NonPositiveQuantity_ReturnsNullAndDoesNotSave(int quantity)
    {
        var newOrder = CreateOrder(ExistingUserId, ExistingProductId);
        newOrder.OrderItems.Single().Quantity = quantity;
        newOrder.TotalSum = ExistingProductPrice * quantity;

        var result = await _orderService.AddOrder(newOrder);

        Assert.Null(result);
        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var newOrder = CreateOrder(ExistingUserId, ExistingProductId);
        _orderRepository.Setup(r => r.AddOrder(newOrder)).ThrowsAsync(new DbUpdateException("Save failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _orderService.AddOrder(newOrder));
    }

    [Fact]
    public async Task GetOrderById_ExistingId_ReturnsOrder()
    {
        var order = new Order { Id = 10, TotalSum = 100 };
        _orderRepository.Setup(r => r.GetOrderById(10)).ReturnsAsync(order);

        var result = await _orderService.GetOrderById(10);

        Assert.Same(order, result);
    }

    [Fact]
    public async Task GetOrderById_MissingId_ReturnsNull()
    {
        _orderRepository.Setup(r => r.GetOrderById(99)).ReturnsAsync((Order)null!);

        var result = await _orderService.GetOrderById(99);

        Assert.Null(result);
    }
}
