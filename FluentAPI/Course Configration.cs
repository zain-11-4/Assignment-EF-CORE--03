using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.FluentAPI
{
    internal class Course_Configration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(e => e.CourseId);
            builder.Property(e => e.Level).IsRequired();
            builder.Property(e => e.Title).IsRequired()
                .HasMaxLength(30);
            builder.Property(e => e.Price).IsRequired()
                .HasPrecision(10,2);

            builder.HasOne(e => e.Instructor)
                .WithMany( i => i.Courses).HasForeignKey(x=>x.FK_instructorId);

            builder.HasOne(e => e.Category)
                .WithMany(t => t.Courses).HasForeignKey(a => a.CategoryId);

        }
    }
}
