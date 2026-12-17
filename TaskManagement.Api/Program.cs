using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Dtos;
using TaskManagement.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Register services in the DI container
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();                      // 2. Build

app.UseHttpsRedirection();
app.UseDefaultFiles();   // "/" → wwwroot/index.html
app.UseStaticFiles();    // serve css, js and images

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!await db.Tasks.AnyAsync())
    {
        db.Tasks.AddRange(
            new TaskItem { Title = "Set up project", Priority = "High" },
            new TaskItem { Title = "Learn EF Core", Category = "Study", SubjectName = ".NET" },
            new TaskItem { Title = "Build the API", Priority = "High", Category = "Work",
                           ProjectName = "Task Management", DueDate = DateTime.UtcNow.AddDays(5) },
            new TaskItem { Title = "Submit the project", DueDate = DateTime.UtcNow.AddDays(-1) });
        await db.SaveChangesAsync();
    }
}

var tasks = app.MapGroup("/api/tasks");

// GET /api/tasks
tasks.MapGet("/", async (string? priority, string? category, bool? done, AppDbContext db) =>
{
    var query = db.Tasks.AsQueryable();

    if (!string.IsNullOrWhiteSpace(priority))
        query = query.Where(t => t.Priority == priority);

    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(t => t.Category == category);

    if (done is not null)
        query = query.Where(t => t.IsCompleted == done);

    return await query
        .OrderBy(t => t.Id)
        .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.IsCompleted, t.Priority, t.DueDate,
                                 t.CreatedAt, t.CompletedAt, t.Category, t.ProjectName, t.SubjectName, t.Notes))
        .ToListAsync();
});

// GET /api/tasks/completed
tasks.MapGet("/completed", async (AppDbContext db) =>
    await db.Tasks
        .Where(t => t.IsCompleted)
        .OrderBy(t => t.Id)
        .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.IsCompleted, t.Priority, t.DueDate,
                                 t.CreatedAt, t.CompletedAt, t.Category, t.ProjectName, t.SubjectName, t.Notes))
        .ToListAsync());

// GET /api/tasks/overdue
tasks.MapGet("/overdue", async (AppDbContext db) =>
    await db.Tasks
        .Where(t => t.DueDate < DateTime.UtcNow && !t.IsCompleted)
        .OrderBy(t => t.DueDate)
        .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.IsCompleted, t.Priority, t.DueDate,
                                 t.CreatedAt, t.CompletedAt, t.Category, t.ProjectName, t.SubjectName, t.Notes))
        .ToListAsync());

// GET /api/tasks/5
tasks.MapGet("/{id:int}", async (int id, AppDbContext db) =>
    await db.Tasks.FindAsync(id) is TaskItem task
        ? Results.Ok(task.ToDto())
        : Results.NotFound());

// POST /api/tasks
tasks.MapPost("/", async (CreateTaskDto dto, AppDbContext db) =>
{
    var error = TaskRules.Validate(dto.Title, dto.Priority, dto.Category, dto.ProjectName, dto.SubjectName);
    if (error is not null)
        return Results.BadRequest(error);

    var task = new TaskItem
    {
        Title = dto.Title.Trim(),
        Description = TaskRules.Clean(dto.Description),
        Priority = dto.Priority,
        DueDate = dto.DueDate,
        Notes = TaskRules.Clean(dto.Notes)
    };
    TaskRules.ApplyCategory(task, dto.Category, dto.ProjectName, dto.SubjectName);

    db.Tasks.Add(task);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tasks/{task.Id}", task.ToDto());
});

// PUT /api/tasks/5
tasks.MapPut("/{id:int}", async (int id, UpdateTaskDto dto, AppDbContext db) =>
{
    var error = TaskRules.Validate(dto.Title, dto.Priority, dto.Category, dto.ProjectName, dto.SubjectName);
    if (error is not null)
        return Results.BadRequest(error);

    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();

    if (dto.IsCompleted && !task.IsCompleted)
        task.CompletedAt = DateTime.UtcNow;
    else if (!dto.IsCompleted)
        task.CompletedAt = null;

    task.Title = dto.Title.Trim();
    task.Description = TaskRules.Clean(dto.Description);
    task.IsCompleted = dto.IsCompleted;
    task.Priority = dto.Priority;
    task.DueDate = dto.DueDate;
    task.Notes = TaskRules.Clean(dto.Notes);
    TaskRules.ApplyCategory(task, dto.Category, dto.ProjectName, dto.SubjectName);

    await db.SaveChangesAsync();          // UPDATE only changed columns
    return Results.NoContent();
});

// PATCH /api/tasks/5/complete
tasks.MapPatch("/{id:int}/complete", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();

    if (!task.IsCompleted)
    {
        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }
    return Results.NoContent();
});

// PATCH /api/tasks/5/notes
tasks.MapPatch("/{id:int}/notes", async (int id, UpdateNotesDto dto, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();

    task.Notes = TaskRules.Clean(dto.Notes);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE /api/tasks/5
tasks.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();
    db.Tasks.Remove(task);
    await db.SaveChangesAsync();          // DELETE FROM Tasks WHERE Id = 5
    return Results.NoContent();
});

app.Run();                                      // 4. Run
