using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UserCases
{
    public class CaseBill : IBillUseCase
    {
        private readonly IBill _repositoryBill;

        public CaseBill(IBill repositoryBill)
        {
            _repositoryBill = repositoryBill ?? throw new ArgumentNullException(nameof(repositoryBill));
        }

        public async Task<BillDto?> GetBillByAsync(Guid id, CancellationToken ct = default)
        {
            var bill = await _repositoryBill.getBillBy(id, ct);
            return bill is null ? null : ToDto(bill);
        }

        public async Task<IReadOnlyList<BillDto>> GetPaymentsAsync(CancellationToken ct = default)
        {
            var payments = await _repositoryBill.getPayments(ct);
            return payments.Select(ToDto).ToArray();
        }

        public void GenerateBill(BillDto bill, BillDetailsDto details)
        {
            ArgumentNullException.ThrowIfNull(bill);
            ArgumentNullException.ThrowIfNull(details);
            _repositoryBill.generateBill(ToEntity(bill), ToEntity(details));
        }

        private static BillDto ToDto(Bills bill)
        {
            return new BillDto(
                bill.Id,
                bill.OrderIde,
                bill.CashierId,
                bill.Subtotal,
                bill.Tax,
                bill.Tip,
                bill.Total,
                bill.PaymentMethod,
                bill.PaidAt);
        }

        private static Bills ToEntity(BillDto bill)
        {
            return new Bills
            {
                Id = bill.Id,
                OrderIde = bill.OrderIde,
                CashierId = bill.CashierId,
                Subtotal = bill.Subtotal,
                Tax = bill.Tax,
                Tip = bill.Tip,
                Total = bill.Total,
                PaymentMethod = bill.PaymentMethod,
                PaidAt = bill.PaidAt
            };
        }

        private static BillDetails ToEntity(BillDetailsDto details)
        {
            return new BillDetails
            {
                Id = details.Id,
                BillId = details.BillId,
                MenuId = details.MenuId,
                Quantity = details.Quantity,
                UnitPrice = details.UnitPrice,
                LineTotal = details.LineTotal
            };
        }
    }
}
