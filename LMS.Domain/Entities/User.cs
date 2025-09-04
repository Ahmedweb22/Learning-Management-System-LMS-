using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // e.g., "Student", "Instructor", "Admin"
        public ICollection<Course> Courses { get; set; } // Courses the user is enrolled in or teaching
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
