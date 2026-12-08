using Assignment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.FluentAPI
{
    internal class Enrollment_configration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.Property(e => e.Progresspercentage)
                .HasPrecision(5,2).IsRequired();

            builder.Property(e => e.EnrollmentDate).IsRequired();
            builder.Property(e => e.Statues).IsRequired();


            builder.HasKey(e => new { e.StudentId, e.CourseId });

            builder.HasOne(e => e.Courses)
                .WithMany(c => c.Course_EnrollMent)
                .HasForeignKey(e=>e.CourseId);

            builder.HasOne(e => e.Students)
                .WithMany(p => p.Student_Enrollment).HasForeignKey(e => e.StudentId);
        }
    }
}
