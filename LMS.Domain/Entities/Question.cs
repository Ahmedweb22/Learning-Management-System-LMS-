using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Domain.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public ICollection<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public Exam Exam { get; set; }
    }
}
