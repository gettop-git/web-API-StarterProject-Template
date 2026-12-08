using AutoMapper;
using DTO;
using Entities;

namespace web_api.Tests.Unit;

[Trait("Category", "Unit")]
public class MapperTests
{
    private readonly MapperConfiguration _configuration;
    private readonly IMapper _mapper;

    public MapperTests()
    {
        _configuration = new MapperConfiguration(cfg => cfg.AddProfile<web_api.Mapper>());
        _mapper = _configuration.CreateMapper();
    }

    [Fact]
    public void Configuration_IsValid()
    {
        var exception = Record.Exception(() => _configuration.AssertConfigurationIsValid());

        Assert.Null(exception);
    }

    [Fact]
    public void Product_ToProductDTO_MapsAllFields()
    {
        var product = new Product
        {
            Id = 3,
            ProductName = "Ball",
            Price = 25.5m,
            Description = "Red ball",
            ImageName = "ball.png",
            Category = new Category { Id = 1, CategoryName = "Toys" }
        };

        var dto = _mapper.Map<ProductDTO>(product);

        Assert.Equal(new ProductDTO(3, "Ball", "Toys", 25.5m, "Red ball", "ball.png"), dto);
    }

    [Fact]
    public void Product_WithoutCategory_ToProductDTO_CategoryNameIsNull()
    {
        var product = new Product { Id = 3, ProductName = "Ball", Category = null };

        var dto = _mapper.Map<ProductDTO>(product);

        Assert.Null(dto.CategoryName);
    }

    [Fact]
    public void EmptyProductList_ToProductDTOList_ReturnsEmptyList()
    {
        var dtos = _mapper.Map<IEnumerable<ProductDTO>>(new List<Product>());

        Assert.Empty(dtos);
    }

    [Fact]
    public void Category_ToCategoryDTO_MapsIdAndName()
    {
        var category = new Category { Id = 1, CategoryName = "Toys" };

        var dto = _mapper.Map<CategoryDTO>(category);

        Assert.Equal(new CategoryDTO("Toys", 1), dto);
    }

    [Fact]
    public void UserDTORequest_ToUser_MapsAllFields()
    {
        var request = new UserDTORequest("dana@test.com", "Gx7!pLq9#vR2zT", "Dana", "Levi");

        var user = _mapper.Map<User>(request);

        Assert.Equal(0, user.Id);
        Assert.Equal("dana@test.com", user.Email);
        Assert.Equal("Gx7!pLq9#vR2zT", user.Password);
        Assert.Equal("Dana", user.FirstName);
        Assert.Equal("Levi", user.LastName);
    }

    [Fact]
    public void User_ToUserDTOResponse_MapsAllFields()
    {
        var user = new User { Id = 7, Email = "dana@test.com", Password = "secret", FirstName = "Dana", LastName = "Levi" };

        var dto = _mapper.Map<UserDTOResponse>(user);

        Assert.Equal(new UserDTOResponse(7, "dana@test.com", "Dana", "Levi"), dto);
    }

    [Fact]
    public void UserDTOResponse_DoesNotExposePassword()
    {
        var passwordProperty = typeof(UserDTOResponse).GetProperty("Password");

        Assert.Null(passwordProperty);
    }

    [Fact]
    public void OrderDTORequest_ToOrder_MapsOrderItems()
    {
        var request = new OrderDTORequest(1, new DateTime(2026, 12, 6), 75m, new List<OrderItemDTORequest>
        {
            new(ProductId: 4, Quentity: 2),
            new(ProductId: 5, Quentity: 1)
        });

        var order = _mapper.Map<Order>(request);

        Assert.Collection(order.OrderItems,
            item => { Assert.Equal(4, item.ProductId); Assert.Equal(2, item.Quentity); },
            item => { Assert.Equal(5, item.ProductId); Assert.Equal(1, item.Quentity); });
    }

    [Fact]
    public void OrderDTORequest_EmptyItems_ToOrder_HasNoItems()
    {
        var request = new OrderDTORequest(1, DateTime.Today, 0m, new List<OrderItemDTORequest>());

        var order = _mapper.Map<Order>(request);

        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void OrderDTORequest_NullItems_ToOrder_HasEmptyItemList()
    {
        var request = new OrderDTORequest(1, DateTime.Today, 0m, null!);

        var order = _mapper.Map<Order>(request);

        Assert.NotNull(order.OrderItems);
        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void OrderDTORequest_ToOrder_MapsUserId()
    {
        var request = new OrderDTORequest(1, DateTime.Today, 10m, new List<OrderItemDTORequest>());

        var order = _mapper.Map<Order>(request);

        Assert.Equal(1, order.UserId);
    }

    [Fact]
    public void LogInUserDTO_ToUserin_MapsEmailAndPassword()
    {
        var logInUser = new LogInUserDTO("dana@test.com", "Gx7!pLq9#vR2zT");

        var userin = _mapper.Map<Userin>(logInUser);

        Assert.Equal("dana@test.com", userin.Email);
        Assert.Equal("Gx7!pLq9#vR2zT", userin.Password);
    }

    [Fact]
    public void Order_ToOrderDTOResponse_MapsIdAndProductNames()
    {
        var order = new Order
        {
            Id = 10,
            UserId = 1,
            TotalSum = 75m,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = 4, Quentity = 2, Product = new Product { ProductName = "Ball" } },
                new() { ProductId = 5, Quentity = 1, Product = new Product { ProductName = "Book" } }
            }
        };

        var dto = _mapper.Map<OrderDTOResponse>(order);

        Assert.Equal(10, dto.Id);
        Assert.Equal(new[] { "Ball", "Book" }, dto.OrderItems.Select(item => item.ProductName));
    }

    [Fact]
    public void OrderItem_WithoutProduct_ToOrderItemDTOResponse_ProductNameIsNull()
    {
        var orderItem = new OrderItem { ProductId = 4, Quentity = 2, Product = null };

        var dto = _mapper.Map<OrderItemDTOResponse>(orderItem);

        Assert.Null(dto.ProductName);
    }

    [Fact]
    public void Order_WithoutUser_ToOrderDTOResponse_UserIdIsZero()
    {
        var order = new Order { Id = 10, UserId = null };

        var dto = _mapper.Map<OrderDTOResponse>(order);

        Assert.Equal(0, dto.UserId);
    }

    [Fact]
    public void NullOrder_ToOrderDTOResponse_ReturnsNull()
    {
        var dto = _mapper.Map<Order, OrderDTOResponse>(null!);

        Assert.Null(dto);
    }
}
