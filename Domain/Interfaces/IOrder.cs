using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IOrder
    {
        Task<Orders?> GetOrderStatus(string status, CancellationToken ct = default);
        Task<OrderDetails?> GetOrderDetails(string orderId, CancellationToken ct = default);
        void add(Orders orders, OrderDetails orderDetails, CancellationToken ct = default);
        void delete(Orders orders, CancellationToken ct = default);
        void update(Orders orders, CancellationToken ct = default);
    }
}
