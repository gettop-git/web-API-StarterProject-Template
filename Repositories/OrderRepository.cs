using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        MyStorDBContext _context;
        public OrderRepository(MyStorDBContext _context)
        {
            this._context = _context;

        }
        public async Task<Order> AddOrder(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return await GetOrderById(order.Id);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await _context.Orders
                .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
    }
}
