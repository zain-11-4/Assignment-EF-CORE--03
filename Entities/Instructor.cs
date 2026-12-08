using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Assignment.Entities
{
    internal class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        
        [EmailAddress]
        public string EmailAddress { get; set; }
        public string? ShortBio { get; set; }
        public DateTime JoinedDate { get; set; }

        #region Relasion With Course
        public ICollection<Course> Courses { get; set; }
        #endregion

    }
}
