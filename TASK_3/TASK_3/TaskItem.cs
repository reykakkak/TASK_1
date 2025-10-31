using System;

namespace TaskManagerApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsCompleted { get; set; }

        public TaskItem(int id, string title, string description, DateTime dueDate, TaskPriority priority)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            IsCompleted = false;
        }

        // Проверка, нужно ли уведомление (за 1 день до срока)
        public bool NeedsNotification()
        {
            return !IsCompleted && (DueDate - DateTime.Now).TotalDays <= 1;
        }

        public string GetPriorityText()
        {
            return Priority switch
            {
                TaskPriority.Low => "Низкий",
                TaskPriority.Medium => "Средний",
                TaskPriority.High => "Высокий",
                TaskPriority.Critical => "Критический",
                _ => "Неизвестно"
            };
        }
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Critical
    }
}