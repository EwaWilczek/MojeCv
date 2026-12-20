using Microsoft.EntityFrameworkCore;
using MojeCV.Models;

namespace MojeCV.Data;

public class CvContext : DbContext
{
    public CvContext(DbContextOptions<CvContext> options) : base(options) { }

    public DbSet<Osoba> Osoba { get; set; } = default!;
    public DbSet<Doswiadczenie> Doswiadczenie { get; set; } = default!;
    public DbSet<Umiejetnosc> Umiejetnosc { get; set; } = default!;
}

