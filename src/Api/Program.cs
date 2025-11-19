using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddDbContext<DioTivit.Tarefas.Infrastructure.Persistence.TarefasDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default")
             ?? builder.Configuration["ConnectionStrings:Default"]
             ?? "Server=localhost;Database=TarefasDb;Trusted_Connection=True;TrustServerCertificate=True";
    opt.UseSqlServer(cs);
});

builder.Services.AddScoped<DioTivit.Tarefas.Domain.Repositories.ITarefaRepository, DioTivit.Tarefas.Infrastructure.Repositories.TarefaRepository>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.ICriarTarefa, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IAtualizarTarefa, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IExcluirTarefa, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IObterTarefaPorId, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IObterTodos, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IObterPorTitulo, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IObterPorData, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();
builder.Services.AddScoped<DioTivit.Tarefas.Application.UseCases.Interfaces.IObterPorStatus, DioTivit.Tarefas.Application.UseCases.Implementacoes.TarefaUseCases>();

 

var app = builder.Build();

try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<DioTivit.Tarefas.Infrastructure.Persistence.TarefasDbContext>();
    var retries = int.TryParse(builder.Configuration["DbMigrationRetries"], out var r) ? r : 30;
    var delay = int.TryParse(builder.Configuration["DbMigrationDelayMs"], out var d) ? d : 3000;
    for (var i = 0; i < retries; i++)
    {
        try { db.Database.Migrate(); break; }
        catch { Thread.Sleep(delay); }
    }
}
catch { }

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
