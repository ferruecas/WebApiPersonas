using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApiPersonas.Models;

public partial class PruebaTecnicaContext : DbContext
{
    public PruebaTecnicaContext(DbContextOptions<PruebaTecnicaContext> options) : base(options)
    {

    }

    public DbSet<Persona> Persona { get; set; }
    public DbSet<Comuna> Comuna { get; set; }
    public DbSet<Ciudad> Ciudad { get; set; }
    public DbSet<Region> Region { get; set; }
    public DbSet<Sexo> Sexo { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Persona>().HasIndex(v => v.Id).IsUnique();
        modelBuilder.Entity<Comuna>().HasIndex(v => v.Codigo).IsUnique();
        modelBuilder.Entity<Ciudad>().HasIndex(v => v.Codigo).IsUnique();
        modelBuilder.Entity<Region>().HasIndex(v => v.Codigo).IsUnique();
        modelBuilder.Entity<Sexo>().HasIndex(v => v.Codigo).IsUnique();
    }

}
