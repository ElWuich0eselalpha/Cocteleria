using Microsoft.EntityFrameworkCore;
using MixologyHub.Models;

namespace MixologyHub.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // 🍸 Esta propiedad se convertirá automáticamente en tu tabla "Cocteles" en MySQL
    public DbSet<Coctel> Cocteles { get; set; }
}