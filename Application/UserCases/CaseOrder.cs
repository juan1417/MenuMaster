using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseOrder : IOrderUseCase
    {
        private readonly IOrder _repositoryOrder;

        public CaseOrder(IOrder repositoryOrder)
        {
            _repositoryOrder = repositoryOrder ?? throw new ArgumentNullException(nameof(repositoryOrder));
        }

        public async Task<OrderDto?> GetOrderStatusAsync(string status, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(status);
            var order = await _repositoryOrder.GetOrderStatus(status, ct);
            return order is null ? null : ToDto(order);
        }

        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(orderId);
            var details = await _repositoryOrder.GetOrderDetails(orderId, ct);
            return details is null ? null : ToDto(details);
        }

        public void Add(OrderDto order, OrderDetailsDto details, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(order);
            ArgumentNullException.ThrowIfNull(details);
            _repositoryOrder.add(ToEntity(order), ToEntity(details), ct);
        }

        public void Delete(OrderDto order, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(order);
            _repositoryOrder.delete(ToEntity(order), ct);
        }

        public void Update(OrderDto order, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(order);
            _repositoryOrder.update(ToEntity(order), ct);
        }

        private static OrderDto ToDto(Orders order)
        {
            return new OrderDto(order.Id, order.TableID, order.WaiterID, order.Status, order.TimeSpan);
        }

        private static OrderDetailsDto ToDto(OrderDetails details)
        {
            return new OrderDetailsDto(
                details.Id,
                details.OrderId,
                details.MenuId,
                details.Quantity,
                details.UnitPrice,
                details.Notes,
                details.KitchenStatus);
        }

        private static Orders ToEntity(OrderDto order)
        {
            return new Orders
            {
                Id = order.Id,
                TableID = order.TableID,
                WaiterID = order.WaiterID,
                Status = order.Status,
                TimeSpan = order.TimeSpan
            };
        }

        private static OrderDetails ToEntity(OrderDetailsDto details)
        {
            return new OrderDetails
            {
                Id = details.Id,
                OrderId = details.OrderId,
                MenuId = details.MenuId,
                Quantity = details.Quantity,
                UnitPrice = details.UnitPrice,
                Notes = details.Notes,
                KitchenStatus = details.KitchenStatus
            };
        }
    }
}
