using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Domain.Entities
{
    public class Grade
    {
    public int Id { get; set; }
        public AppUser Student { get; set; }
        public Exam Exam { get; set; }
        public double Score { get; set; }
        public DateTime DateRecorded { get; set; }
    }
}
