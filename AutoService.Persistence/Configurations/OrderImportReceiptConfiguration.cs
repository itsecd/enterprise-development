using AutoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Persistence.Configurations;

internal sealed class OrderImportReceiptConfiguration : IEntityTypeConfiguration<OrderImportReceipt>
{
    public void Configure(EntityTypeBuilder<OrderImportReceipt> receipt)
    {
        receipt.HasKey(entity => entity.MessageId);
        receipt.Property(entity => entity.MessageId).ValueGeneratedNever();
    }
}
