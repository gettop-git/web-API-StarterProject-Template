using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orderService = new();
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _controller = new OrdersController(_orderService.Object, TestMapper.Create());
    }

    private static Order CreateOrder(int id = 10) => new()
    {
        Id = id,
        UserId = 1,
        Date = new DateTime(2026, 12, 6),
        TotalSum = 75m,
        OrderItems = new List<OrderItem>
        {
            new() { ProductId = 4, Quantity = 2, Product = new Product { ProductName = "Ball" } }
        }
    };

    private static OrderDTORequest CreateRequest(params OrderItemDTORequest[] items) =>
        new(1, new DateTime(2026, 12, 6), 75m, items.ToList());

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkWithOrderDTOResponse()
    {
        _orderService.Setup(s => s.GetOrderById(10)).ReturnsAsync(CreateOrder(10));

        var response = await _controller.Get(10);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var order = Assert.IsType<OrderDTOResponse>(ok.Value);
        Assert.Equal(10, order.Id);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNoContent()
    {
        _orderService.Setup(s => s.GetOrderById(99)).ReturnsAsync((Order)null!);

        var response = await _controller.Get(99);

        Assert.IsType<NoContentResult>(response.Result);
    }

    [Fact]
    public async Task Post_ValidOrder_ReturnsCreatedAtGet()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateOrder(10));

        var response = await _controller.Post(CreateRequest(new OrderItemDTORequest(4, 2)));

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal("Get", created.ActionName);
        Assert.Equal(10, created.RouteValues!["id"]);
        Assert.IsType<OrderDTOResponse>(created.Value);
    }

    [Fact]
    public async Task Post_ValidOrder_PassesItemsToService()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateOrder());

        await _controller.Post(CreateRequest(new OrderItemDTORequest(4, 2), new OrderItemDTORequest(5, 1)));

        _orderService.Verify(s => s.AddOrder(It.Is<Order>(o =>
            o.UserId == 1 && o.OrderItems.Count == 2)), Times.Once);
    }

    [Fact]
    public async Task Post_TotalSumMismatch_ReturnsBadRequestWithMessage()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ThrowsAsync(new OrderTotalMismatchException());

        var response = await _controller.Post(CreateRequest(new OrderItemDTORequest(4, 2)));

        var badRequest = Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.Equal("The order total does not match the product prices", badRequest.Value);
    }

    [Fact]
    public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

        var response = await _controller.Post(CreateRequest(new OrderItemDTORequest(4, 2)));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }
}
