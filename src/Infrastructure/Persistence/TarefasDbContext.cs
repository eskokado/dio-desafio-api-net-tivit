using DioTivit.Tarefas.Domain.Entities;
using DioTivit.Tarefas.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace DioTivit.Tarefas.Infrastructure.Persistence;

public class TarefasDbContext : DbContext
{
    public TarefasDbContext(DbContextOptions<TarefasDbContext> options) : base(options) { }

    public DbSet<Tarefa> Tarefas => Set<Tarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarefa>(builder =>
        {
            builder.ToTable("Tarefas");
            builder.HasKey(x => x.Id);

            builder.OwnsOne(x => x.Titulo, vo =>
            {
                vo.Property(p => p.Valor)
                    .HasColumnName("Titulo")
                    .HasMaxLength(Titulo.MaxLength)
                    .IsRequired();
            });

            builder.OwnsOne(x => x.Descricao, vo =>
            {
                vo.Property(p => p.Valor)
                    .HasColumnName("Descricao")
                    .HasMaxLength(Descricao.MaxLength)
                    .IsRequired(false);
            });

            builder.Property(x => x.Data)
                .HasColumnName("Data")
                .IsRequired();

            builder.Property(x => x.Status)
                .HasColumnName("Status")
                .IsRequired();
        });
    }
}