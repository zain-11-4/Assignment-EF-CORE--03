using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.FluentAPI
{
    internal class Insructor_Configration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(e => e.InstructorId);
            builder.Property(e => e.EmailAddress).IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.FullName).IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.JoinedDate).IsRequired();

        }
    }
}
