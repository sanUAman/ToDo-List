using System;
using System.ComponentModel.DataAnnotations;

namespace ToDoMVC.Models;

public enum Priority { Low = 0, Medium = 1, High = 2 }

public class TodoItem
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Display(Name = "Готово?")]
    public bool IsDone { get; set; }

    [Display(Name = "Дедлайн")]
    [DataType(DataType.Date)]
    public DateTime? DueAt { get; set; }

    [Display(Name = "Пріоритет")]
    public Priority Priority { get; set; } = Priority.Medium;

    [Display(Name = "Створено")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
