using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Entities
{
    internal class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime DateOfBirth { get; set; }

        #region Relasion student-course
        public ICollection<Enrollment> Student_Enrollment { get; set; }

        #endregion
    }
}
