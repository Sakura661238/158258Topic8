using System.Collections.Generic;
using System.Data.Entity;
using Topic8.Models;

namespace Topic8.Models
{
    public class CampusDbContext : DbContext
    {
        // Constructor: Specify the connection string name (which needs to be configured in the Web.config file)
        public CampusDbContext() : base("name=CampusDbConnection")
        {
        }

        // Database table mapping: DbSet corresponds to the table in the database.
        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}