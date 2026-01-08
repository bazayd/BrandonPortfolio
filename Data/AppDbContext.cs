using Microsoft.EntityFrameworkCore;

namespace BrandonPortfolio.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }

        public DbSet<WorkExperiences> WorkExperiences { get; set; }
        public DbSet<Projects> Projects { get; set; }
    }

    public class WorkExperiences
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Employer { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
    }

    public class Projects
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
    }
}