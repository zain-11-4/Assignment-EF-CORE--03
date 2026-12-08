using Assignment.Enums;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Assignment.Entities
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Flag { get; set; }
        public CourseLevel Level { get; set; }
        public DateTime? PublishDate { get; set; }

        #region Relasion With Instructor
        public int FK_instructorId { get; set; }
        public Instructor Instructor { get; set; }
        #endregion

        #region Relasion with catregory
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        #endregion

        #region Relasion student-course
        public ICollection<Enrollment> Course_EnrollMent { get; set; }
        #endregion
    }
}
