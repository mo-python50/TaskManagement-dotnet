using TaskManagement.Api.Models;

namespace TaskManagement.Api.Dtos;

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    string Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    string Category,
    string? ProjectName,
    string? SubjectName,
    string? Notes);

public record CreateTaskDto(
    string Title,
    string? Description = null,
    string Priority = "Medium",
    DateTime? DueDate = null,
    string Category = "Other",
    string? ProjectName = null,
    string? SubjectName = null,
    string? Notes = null);

public record UpdateTaskDto(
    string Title,
    string? Description,
    bool IsCompleted,
    string Priority = "Medium",
    DateTime? DueDate = null,
    string Category = "Other",
    string? ProjectName = null,
    string? SubjectName = null,
    string? Notes = null);

public record UpdateNotesDto(string? Notes);

public static class TaskMapping
{
    public static TaskDto ToDto(this TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.IsCompleted, t.Priority, t.DueDate, t.CreatedAt,
            t.CompletedAt, t.Category, t.ProjectName, t.SubjectName, t.Notes);
}

public static class TaskRules
{
    public static readonly string[] Priorities = ["Low", "Medium", "High"];
    public static readonly string[] Categories = ["Work", "Study", "Other"];

    public static string? Validate(string? title, string? priority, string? category,
                                   string? projectName, string? subjectName)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Title is required.";

        if (title.Length > 200)
            return "Title must be 200 characters or less.";

        if (priority is null || !Priorities.Contains(priority))
            return "Priority must be Low, Medium or High.";

        if (category is null || !Categories.Contains(category))
            return "Category must be Work, Study or Other.";

        if (category == "Work" && string.IsNullOrWhiteSpace(projectName))
            return "Project name is required for work tasks.";

        if (category == "Study" && string.IsNullOrWhiteSpace(subjectName))
            return "Subject name is required for study tasks.";

        return null;
    }

    public static void ApplyCategory(TaskItem task, string category, string? projectName, string? subjectName)
    {
        task.Category = category;
        task.ProjectName = category == "Work" ? projectName!.Trim() : null;
        task.SubjectName = category == "Study" ? subjectName!.Trim() : null;
    }

    public static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
