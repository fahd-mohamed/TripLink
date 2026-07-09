using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Entities;

namespace TripLink.Persistence.Data.Configurations
{
    public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
    {
        public void Configure(EntityTypeBuilder<WalletTransaction> builder)
        {
            builder.ToTable("WalletTransactions");

            builder.HasKey(wt => wt.Id);
            builder.Property(wt => wt.BalanceAfterTransaction)
       .HasColumnType("decimal(18,2)");
            builder.Property(wt => wt.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(wt => wt.Type)
                   .IsRequired();

            builder.Property(wt => wt.Description)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(wt => wt.ReferenceNumber)
                   .HasMaxLength(100);

            builder.HasOne(wt => wt.Wallet)
                   .WithMany(w => w.Transactions)
                   .HasForeignKey(wt => wt.WalletId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}