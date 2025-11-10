using EasyLearnWithCA.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Entities
{
    public class Course : BaseEnitity, IDeleteableEntity
    {
        [Key]
        public int CourseId { get; set; }

        [Required, MaxLength(30)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(CategoryCourse))]
        public int CategoryCourseId { get; set; }
        public CategoryCourse? CategoryCourse { get; set; }

        [ForeignKey(nameof(Teacher))]
        public string TeacherId { get; set; } = string.Empty;
        public ApplicationUser? Teacher { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }

        public int MaxNumberOfEnroll { get; set; }
    }
}
