using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Topic8.Models
{
    public class UniversityCampus
    {
        [Key] // Mark as primary key
        public int ID { get; set; }

        [Required] // Non-empty constraint
        [StringLength(100)] // Length limit
        public string Name { get; set; }

        // Navigation attribute: A campus contains multiple students (the "one" side of a many-to-one relationship)
        public ICollection<Student> Students { get; set; }
    }
}