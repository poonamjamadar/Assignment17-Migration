using System.ComponentModel.DataAnnotations;

namespace Assignment17_Migration.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Course { get; set; } = string.Empty;

        public int Year { get; set; }
    }
}
