using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurando a porta dinâmica para rodar na nuvem (Render/Cloud)
// Isso garante que o servidor escute na porta que o ambiente Cloud definir
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Configurando o banco de dados SQLite local
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tarefas.db"));

// Habilitando CORS
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// ==========================================
// ENDPOINTS DA API (Rotas)
// ==========================================

// 1. Listar tarefas
app.MapGet("/api/tarefas/{userName}", async (string userName, AppDbContext db) =>
{
    var tarefas = await db.Tarefas.Where(t => t.UserName == userName).ToListAsync();
    return Results.Ok(tarefas);
});

// 2. Criar tarefa
app.MapPost("/api/tarefas", async (Tarefa novaTarefa, AppDbContext db) =>
{
    db.Tarefas.Add(novaTarefa);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tarefas/{novaTarefa.Id}", novaTarefa);
});

// 3. Alternar status (Concluído/Não Concluído)
app.MapPut("/api/tarefas/{id}", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();

    tarefa.Completed = !tarefa.Completed;
    await db.SaveChangesAsync();
    
    return Results.NoContent();
});

// 4. Editar Texto e Categoria da tarefa
app.MapPut("/api/tarefas/editar/{id}", async (int id, Tarefa tarefaAtualizada, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();

    tarefa.Text = tarefaAtualizada.Text;
    tarefa.Category = tarefaAtualizada.Category;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// 5. Deletar tarefa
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

// ==========================================
// MODELOS DE DADOS
// ==========================================

public class Tarefa
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Category { get; set; } = "Geral";
    public bool Completed { get; set; }
    public string UserName { get; set; } = string.Empty; 
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
}