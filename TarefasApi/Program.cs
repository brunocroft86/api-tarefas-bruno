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

// ==========================================
// ENDPOINTS DA API
// ==========================================

// 1. Listar tarefas
app.MapGet("/api/tarefas/{userName}", async (string userName, AppDbContext db) =>
{
    return Results.Ok(await db.Tarefas.Where(t => t.UserName == userName).ToListAsync());
});

// 2. Criar tarefa (Com bloqueio inteligente para utilizadores gratuitos)
app.MapPost("/api/tarefas", async (Tarefa novaTarefa, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == novaTarefa.UserName);
    
    // Se o utilizador não existir no banco, impede a criação
    if (user == null) return Results.BadRequest("Utilizador não encontrado.");

    // Se NÃO for Premium, aplica o limite de 5
    if (!user.IsPremium)
    {
        var count = await db.Tarefas.CountAsync(t => t.UserName == novaTarefa.UserName);
        if (count >= 5) 
        {
            return Results.BadRequest("Limite de 5 tarefas atingido. Assine o plano Premium para ilimitado!");
        }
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

// 6. Registo
app.MapPost("/api/register", async (User user, AppDbContext db) =>
{
    var existe = await db.Users.AnyAsync(u => u.Username == user.Username);
    if (existe) return Results.BadRequest("Utilizador já existe!");
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Created($"/api/users/{user.Id}", user);
});

// 7. Login
app.MapPost("/api/login", async (User loginDto, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == loginDto.Username && u.Password == loginDto.Password);
    if (user is null) return Results.Unauthorized();
    return Results.Ok(new { Message = "Login com sucesso!", IsPremium = user.IsPremium });
});

// 8. Cheat Code (Simular pagamento Premium)
app.MapPost("/api/upgrade/{username}", async (string username, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
    if (user == null) return Results.NotFound("Utilizador não encontrado.");
    user.IsPremium = true;
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Conta atualizada para Premium com sucesso!" });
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