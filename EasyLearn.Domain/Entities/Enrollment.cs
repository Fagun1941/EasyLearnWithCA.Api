using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Entities
{
    public class Enrollment : BaseEnitity
    {
        [Key]
        public int Id { get; set; }
        public required string StudentId { get; set; }
        public required int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.Now;
        public ApplicationUser? Student { get; set; }
        public Course? Course { get; set; }
    }
}
