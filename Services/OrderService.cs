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
            if (!await _userRepository.UserExists(order.UserId.Value))
                return false;
            IEnumerable<int> productIds = order.OrderItems.Select(item => item.ProductId);
            return await _productsRepository.AllProductsExist(productIds);
        }
    }
}
