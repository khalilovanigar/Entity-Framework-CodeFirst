using Microsoft.EntityFrameworkCore;
using EF_CodeFirst.Models;
using static System.Reflection.Metadata.BlobBuilder;
using System.Collections.Generic;
namespace EF_CodeFirst.Context;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=STHQ012B-04;Initial Catalog=LibraryDb2;User ID=admin;Password=admin;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        base.OnConfiguring(optionsBuilder);
    }

    public DbSet<Students> Students { get; set; }
    public DbSet<Books> Books { get; set; }
    public DbSet<Authors> Authorss { get; set; }
    public DbSet<BookTypes> BookTypes { get; set; }
    public DbSet<Operations> Operations { get; set; }
}