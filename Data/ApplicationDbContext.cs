using Microsoft.EntityFrameworkCore;
using QualityReview.Models;
namespace QualityReview.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Inspection> Inspections { get; set; }
}