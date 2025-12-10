using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EiMoto.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Onibus> Onibus { get; set; } = default!;

    public DbSet<Linha> Linha { get; set; } = default!;

    public DbSet<Pagamento> Pagamento { get; set; } = default!;

    public DbSet<Ponto> Ponto { get; set; } = default!;

    public DbSet<Usuario> Usuario { get; set; } = default!;

    public DbSet<Reclamacao> Reclamacao { get; set; } = default!;
}
