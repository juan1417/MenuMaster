using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IBill
    {
        Task<Bills?> getBillBy(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<Bills>> getPayments(CancellationToken ct = default);
        void generateBill(Bills bills, BillDetails details);
    }
}
