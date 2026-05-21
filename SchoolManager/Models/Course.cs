using System.ComponentModel.DataAnnotations;

namespace SchoolManager.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Credits { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
