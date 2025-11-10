using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public required string FullName { get; set; }
        public int? age { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool TeacherRequested { get; set; } = false;
        public bool IsTeacherApproved { get; set; } = false;
        public ICollection<Enrollment> Enrollments { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
