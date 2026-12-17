using Application.DTOs;

namespace Application.Interfaces
{
    public interface IBillUseCase
    {
        Task<BillDto?> GetBillByAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<BillDto>> GetPaymentsAsync(CancellationToken ct = default);
        void GenerateBill(BillDto bill, BillDetailsDto details);
    }
}
