using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DioTivit.Tarefas.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TarefasDbContext>
{
    public TarefasDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TarefasDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost;Database=TarefasDb;Trusted_Connection=True;TrustServerCertificate=True");
        return new TarefasDbContext(optionsBuilder.Options);
    }
}