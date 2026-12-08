using Assignment.Enums;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Assignment.Entities
{
    internal class Enrollment
    {
        public DateTime EnrollmentDate { get; set; }
        public decimal Progresspercentage { get; set; }
        public StatuesOfEnrollment Statues { get; set; }
        public int? FinalGrage { get; set; }

        #region Relasion student-course
        public Student Students { get; set; }
        public int StudentId { get; set; }
        public Course Courses { get; set; }
        public int CourseId { get; set; }

        #endregion

    }
}
