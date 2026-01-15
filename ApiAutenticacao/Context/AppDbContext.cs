using ApiAutenticacao.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAutenticacao.Context;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<User>(entity => {

            entity.ToTable("usuario");
            entity.HasKey(e => e.Id);
            entity.Property(e=> e.Nome).IsRequired().HasColumnName("nome").HasMaxLength(150);
            entity.Property(e=> e.Email).IsRequired().HasColumnName("email").HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e=> e.PasswordHash).IsRequired();
        });
    }
}
