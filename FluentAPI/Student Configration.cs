using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.FluentAPI
{
    internal class Student_Configration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(e => e.StudentId);
            builder.Property(e => e.FullName).HasMaxLength(50)
                .IsRequired();
            builder.Property(e => e.EmailAddress).HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.DateOfBirth).IsRequired();
        }
    }
}
