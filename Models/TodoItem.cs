using System;
using System.ComponentModel.DataAnnotations;

namespace ToDoMVC.Models;

public enum Priority { Низький = 0, Середній = 1, Високий = 2 }

public class TodoItem
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Display(Name = "Готово?")]
    public bool IsDone { get; set; }

    [Display(Name = "Дедлайн")]
    [DataType(DataType.Date)]
    public DateTime? DueAt { get; set; }

    [Display(Name = "Пріоритет")]
    public Priority Priority { get; set; } = Priority.Середній;

    [Display(Name = "Створено")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Опис")]
    public string Discription { get; set; } = "";
}
