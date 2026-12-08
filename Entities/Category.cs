using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Entities
{
    internal class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string? Description { get; set; }

        #region Relasion With Course
        public ICollection<Course> Courses { get; set; }
        #endregion

        #region Unary RelasionShip
        public ICollection<Category> Sub_Categories { get; set; }
        public Category ParentCategory { get; set; }
        public int? ParentCategoryId { get; set; }
        #endregion
    }
}
