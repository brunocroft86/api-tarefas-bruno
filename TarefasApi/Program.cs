using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração de porta dinâmica para compatibilidade com nuvem (Render)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Configuração do banco de dados SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tarefas.db"));

// Habilitar CORS para permitir que o seu app mobile aceda à API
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

// 2. Criar tarefa (Com bloqueio de 5 tarefas para contas gratuitas)
app.MapPost("/api/tarefas", async (Tarefa novaTarefa, AppDbContext db) =>
{
    // Conta quantas tarefas o utilizador já possui
    var count = await db.Tarefas.CountAsync(t => t.UserName == novaTarefa.UserName);

    // Regra de negócio: Limite de 5 tarefas
    if (count >= 5) 
    {
        return Results.BadRequest("Limite de 5 tarefas atingido. Assine o plano Premium para ilimitado!");
    }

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

// Inicialização do banco de dados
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
}using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração de porta dinâmica para nuvem (Render)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Configuração do banco de dados SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tarefas.db"));

// Habilitar CORS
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

// 2. Criar tarefa (Com bloqueio de 5 tarefas para contas gratuitas)
app.MapPost("/api/tarefas", async (Tarefa novaTarefa, AppDbContext db) =>
{
    var count = await db.Tarefas.CountAsync(t => t.UserName == novaTarefa.UserName);

    // Regra de negócio: Limite de 5 tarefas (Em breve checaremos IsPremium aqui)
    if (count >= 5) 
    {
        return Results.BadRequest("Limite de 5 tarefas atingido. Assine o plano Premium para ilimitado!");
    }

    db.Tarefas.Add(novaTarefa);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tarefas/{novaTarefa.Id}", novaTarefa);
});

// 3. Alternar status
app.MapPut("/api/tarefas/{id}", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();

    tarefa.Completed = !tarefa.Completed;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// 4. Editar tarefa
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

// Inicialização do banco de dados (Cria as tabelas Tarefas e Users automaticamente)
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