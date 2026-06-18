using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product", "dbo");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).UseIdentityColumn();

            builder.Property(e => e.ProductName)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.CreatedOn)
                .HasColumnType("DATETIME")
                .IsRequired();

            builder.Property(e => e.ModifiedBy)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.ModifiedOn)
                .HasColumnType("DATETIME")
                .IsRequired(false);
        }
    }
}
