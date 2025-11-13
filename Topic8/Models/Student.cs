using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Topic8.Models;

namespace Topic8.Models
{
    public class Student
    {
        [Key] // Mark as primary key
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        // Foreign key: Links to the primary key ID of UniversityCampus (the "many" side in a one-to-many relationship)
        [ForeignKey("Campus")] // Explicitly specify the foreign key associated with the navigation property
        public int CampusID { get; set; }

        // Navigation attribute: A student belongs to a campus.
        public UniversityCampus Campus { get; set; }
    }
}