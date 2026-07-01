using Microsoft.EntityFrameworkCore;

// 1. ÁREA DE CONFIGURAÇÃO E EXECUÇÃO
var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tarefas.db"));

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// 2. ENDPOINTS DA API
app.MapGet("/api/tarefas/{userName}", async (string userName, AppDbContext db) =>
{
    return Results.Ok(await db.Tarefas.Where(t => t.UserName == userName).ToListAsync());
});

app.MapPost("/api/tarefas", async (Tarefa novaTarefa, AppDbContext db) =>
{
    var count = await db.Tarefas.CountAsync(t => t.UserName == novaTarefa.UserName);
    if (count >= 5) 
    {
        return Results.BadRequest("Limite de 5 tarefas atingido. Assine o plano Premium para ilimitado!");
    }
    db.Tarefas.Add(novaTarefa);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tarefas/{novaTarefa.Id}", novaTarefa);
});

app.MapPut("/api/tarefas/{id}", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();
    tarefa.Completed = !tarefa.Completed;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapPut("/api/tarefas/editar/{id}", async (int id, Tarefa tarefaAtualizada, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();
    tarefa.Text = tarefaAtualizada.Text;
    tarefa.Category = tarefaAtualizada.Category;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/tarefas/{id}", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();
    db.Tarefas.Remove(tarefa);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

// 3. MODELOS DE DADOS (Classes ficam sempre no fim)
public class Tarefa
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Category { get; set; } = "Geral";
    public bool Completed { get; set; }
    public string UserName { get; set; } = string.Empty; 
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsPremium { get; set; } = false;
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
    public DbSet<User> Users => Set<User>();
}