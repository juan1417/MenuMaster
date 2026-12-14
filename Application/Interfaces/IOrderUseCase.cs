using Application.DTOs;

namespace Application.Interfaces
{
    public interface IOrderUseCase
    {
        Task<OrderDto?> GetOrderStatusAsync(string status, CancellationToken ct = default);
        Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default);
        void Add(OrderDto order, OrderDetailsDto details, CancellationToken ct = default);
        void Delete(OrderDto order, CancellationToken ct = default);
        void Update(OrderDto order, CancellationToken ct = default);
    }
}
