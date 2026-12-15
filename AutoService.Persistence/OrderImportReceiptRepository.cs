using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal sealed class OrderImportReceiptRepository(AutoServiceDbContext db) : IOrderImportReceiptRepository
{
    public Task<bool> ContainsAsync(Guid messageId, CancellationToken cancellationToken)
    {
        return db.OrderImportReceipts.AnyAsync(receipt => receipt.MessageId == messageId, cancellationToken);
    }

    public void Add(Guid messageId)
    {
        db.OrderImportReceipts.Add(new OrderImportReceipt { MessageId = messageId });
    }
}
