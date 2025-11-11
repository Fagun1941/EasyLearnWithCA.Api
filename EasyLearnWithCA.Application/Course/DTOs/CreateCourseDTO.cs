using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Application.Course.DTOs
{
    public class CreateCourseDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryCourseId { get; set; }
        public string TeacherId { get; set; } = string.Empty;
        public int MaxNumberEnroll { get; set; }
    }
}
