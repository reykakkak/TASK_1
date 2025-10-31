using System;
using System.Collections.Generic;

namespace TaskManagerApp
{
    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;

        public List<TaskItem> GetAllTasks() => tasks;

        public void AddTask(string title, string description, DateTime dueDate, TaskPriority priority)
        {
            TaskItem task = new TaskItem(nextId++, title, description, dueDate, priority);
            tasks.Add(task);
        }

        public void RemoveTask(int taskId)
        {
            TaskItem taskToRemove = null;
            foreach (var t in tasks)
            {
                if (t.Id == taskId)
                {
                    taskToRemove = t;
                    break;
                }
            }
            if (taskToRemove != null)
                tasks.Remove(taskToRemove);
        }

        public void UpdateTask(TaskItem updatedTask)
        {
            foreach (var t in tasks)
            {
                if (t.Id == updatedTask.Id)
                {
                    t.Title = updatedTask.Title;
                    t.Description = updatedTask.Description;
                    t.DueDate = updatedTask.DueDate;
                    t.Priority = updatedTask.Priority;
                    t.IsCompleted = updatedTask.IsCompleted;
                    break;
                }
            }
        }

        public List<TaskItem> GetPendingTasks()
        {
            List<TaskItem> result = new List<TaskItem>();
            foreach (var t in tasks)
            {
                if (!t.IsCompleted)
                    result.Add(t);
            }
            return result;
        }

        public List<TaskItem> GetTasksNeedingNotification()
        {
            List<TaskItem> result = new List<TaskItem>();
            foreach (var t in tasks)
            {
                if (t.NeedsNotification())
                    result.Add(t);
            }
            return result;
        }

        // Найти задачу по Id
        public TaskItem GetTaskById(int id)
        {
            foreach (var t in tasks)
            {
                if (t.Id == id)
                    return t;
            }
            return null;
        }
    }
}