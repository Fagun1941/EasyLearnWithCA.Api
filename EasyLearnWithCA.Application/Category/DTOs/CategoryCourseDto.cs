using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Application.Category.DTOs
{
    public class CategoryCourseDto
    {
        public CategoryCourseDto(int categoryCourseId, string categoryCourseName, string? courseDescription)
        {
            CategoryCourseId = categoryCourseId;
            CategoryCourseName = categoryCourseName;
            CourseDescription = courseDescription;
        }

        public int CategoryCourseId { get; set; }
        public string CategoryCourseName { get; set; } = string.Empty;
        public string? CourseDescription { get; set; }
    }
}
