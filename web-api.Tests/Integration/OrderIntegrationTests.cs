using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;
using web_api.Controllers;
using web_api.Tests.Helpers;

namespace web_api.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class OrderIntegrationTests : IntegrationTestBase
{
    private readonly OrdersController _controller;
    private User _user = null!;
    private Product _ball = null!;
    private Product _book = null!;

    public OrderIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var orderService = new OrderService(new OrderRepository(_context), new UserRepository(_context), new ProductsRepository(_context));
        _controller = new OrdersController(orderService, TestMapper.Create());
    }

    private async Task SeedUserAndProductsAsync()
    {
        var category = new Category { CategoryName = "Toys" };
        _user = new User { Email = "dana@test.com", Password = "Gx7!pLq9#vR2zT", FirstName = "Dana", LastName = "Levi" };
        _ball = new Product { ProductName = "Ball", Price = 10, Description = "Red ball", ImageName = "ball.png", Category = category };
        _book = new Product { ProductName = "Book", Price = 20, Description = "Novel", ImageName = "book.png", Category = category };
        await SaveSeedAsync(_user, _ball, _book);
    }

    private OrderDTORequest CreateRequest(int userId, params OrderItemDTORequest[] items) =>
        new(userId, new DateTime(2026, 12, 6), 40m, items.ToList());

    [Fact]
    public async Task Post_WithItems_SavesOrderAndItems()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(_user.Id,
            new OrderItemDTORequest(_ball.Id, 2), new OrderItemDTORequest(_book.Id, 1)));

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var orderId = Assert.IsType<OrderDTOResponse>(created.Value).Id;
        _context.ChangeTracker.Clear();
        Assert.Equal(2, await _context.OrderItems.CountAsync(item => item.OrderId == orderId));
    }

    [Fact]
    public async Task Post_WithItems_ReturnsProductNames()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(_user.Id,
            new OrderItemDTORequest(_ball.Id, 2), new OrderItemDTORequest(_book.Id, 1)));

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var dto = Assert.IsType<OrderDTOResponse>(created.Value);
        Assert.Equal(new[] { "Ball", "Book" }, dto.OrderItems.Select(item => item.ProductName).OrderBy(n => n));
    }

    [Fact]
    public async Task Post_WithoutItems_ReturnsBadRequestAndDoesNotSave()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(_user.Id));

        Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.False(await _context.Orders.AnyAsync());
    }

    [Fact]
    public async Task Post_UnknownProduct_ReturnsBadRequest()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(_user.Id, new OrderItemDTORequest(999999, 1)));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task Post_UnknownUser_ReturnsBadRequest()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(999999, new OrderItemDTORequest(_ball.Id, 1)));

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOrderWithItems()
    {
        await SeedUserAndProductsAsync();
        var order = new Order
        {
            UserId = _user.Id,
            Date = new DateTime(2026, 12, 6),
            TotalSum = 40m,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = _ball.Id, Quantity = 2 },
                new() { ProductId = _book.Id, Quantity = 1 }
            }
        };
        await SaveSeedAsync(order);

        var response = await _controller.Get(order.Id);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var dto = Assert.IsType<OrderDTOResponse>(ok.Value);
        Assert.Equal(new[] { "Ball", "Book" }, dto.OrderItems.Select(item => item.ProductName).OrderBy(n => n));
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNoContent()
    {
        var response = await _controller.Get(999999);

        Assert.IsType<NoContentResult>(response.Result);
    }
}
