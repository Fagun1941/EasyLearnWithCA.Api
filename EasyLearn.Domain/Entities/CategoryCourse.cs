using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Entities
{
    public class CategoryCourse
    {
        [Key]
        public int CategoryCourseId { get; set; }

        [Required, MaxLength(50)]
        public string CategoryCourseName { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? CourseDescription { get; set; }
        public ICollection<Course>? Courses { get; set; } = new List<Course>();
    }
}
