using Entities;
using Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class OrderService : IOrderService
    {
        IOrderRepository repo;
        private readonly IUserRepository _userRepository;
        private readonly IProductsRepository _productsRepository;
        public OrderService(IOrderRepository repository, IUserRepository userRepository, IProductsRepository productsRepository)
        {
            this.repo = repository;
            _userRepository = userRepository;
            _productsRepository = productsRepository;
        }
        public async Task<Order> AddOrder(Order order)
        {
            if (!await IsValidOrder(order))
                return null!;
            return await repo.AddOrder(order);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await repo.GetOrderById(id);
        }

        private async Task<bool> IsValidOrder(Order order)
        {
            if (order.OrderItems.Count == 0 || order.UserId == null)
                return false;
            if (order.OrderItems.Any(item => item.Quantity <= 0))
                return false;
            if (!await _userRepository.UserExists(order.UserId.Value))
                return false;

            Dictionary<int, decimal> prices = await _productsRepository.GetProductPrices(
                order.OrderItems.Select(item => item.ProductId));
            if (order.OrderItems.Any(item => !prices.ContainsKey(item.ProductId)))
                return false;

            if (order.TotalSum != CalculateTotal(order.OrderItems, prices))
                throw new OrderTotalMismatchException();
            return true;
        }

        private static decimal CalculateTotal(IEnumerable<OrderItem> items, Dictionary<int, decimal> prices) =>
            items.Sum(item => prices[item.ProductId] * item.Quantity);
    }
}
