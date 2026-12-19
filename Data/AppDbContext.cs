using Microsoft.EntityFrameworkCore;
using EmailJobService.Models;
namespace EmailJobService.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<EmailJob> EmailJobs => Set<EmailJob>();
}