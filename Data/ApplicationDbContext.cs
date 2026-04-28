using Microsoft.EntityFrameworkCore;
using Feedback_System.Models;

namespace Feedback_System.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Feedback> Feedbacks => Set<Feedback>();
}
