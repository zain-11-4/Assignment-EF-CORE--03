using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.FluentAPI
{
    internal class Category_configration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(e => e.CategoryId);
            builder.Property(e => e.CategoryName).IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Description)
                .HasMaxLength(50);


            builder.HasOne(e => e.ParentCategory)
                .WithMany(p => p.Sub_Categories).HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
