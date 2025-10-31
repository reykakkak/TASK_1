#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TaskManagerApp
{
    public partial class Form1 : Form
    {
        private TaskManager? taskManager;

        public Form1()
        {
            InitializeComponent();
            taskManager = new TaskManager();

            // Заполняем ComboBox приоритетов на русском
            if (comboBoxPriority != null)
            {
                comboBoxPriority.Items.Clear();
                comboBoxPriority.Items.Add("Низкий");
                comboBoxPriority.Items.Add("Средний");
                comboBoxPriority.Items.Add("Высокий");
                comboBoxPriority.Items.Add("Критический");
                comboBoxPriority.SelectedIndex = 0;
            }

            // Настройка таймера уведомлений
            if (timerNotifications != null)
            {
                timerNotifications.Interval = 60000; // 1 минута
                timerNotifications.Tick += timerNotifications_Tick;
                timerNotifications.Start();
            }
        }

        private void UpdateTaskList()
        {
            if (listBoxTasks == null || taskManager == null) return;

            listBoxTasks.Items.Clear();
            List<TaskItem> allTasks = taskManager.GetAllTasks() ?? new List<TaskItem>();

            foreach (var task in allTasks)
            {
                string title = task?.Title ?? "(без названия)";
                string priorityText = task?.GetPriorityText() ?? "(неизвестно)";
                string statusText = task != null && task.IsCompleted ? "Выполнено" : "В процессе";

                listBoxTasks.Items.Add($"{task?.Id ?? 0}. {title} | {priorityText} | {statusText}");
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtTitle == null || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!");
                return;
            }

            TaskPriority priority;
            string selectedPriority = comboBoxPriority?.SelectedItem?.ToString() ?? "Низкий";

            switch (selectedPriority)
            {
                case "Низкий":
                    priority = TaskPriority.Low;
                    break;
                case "Средний":
                    priority = TaskPriority.Medium;
                    break;
                case "Высокий":
                    priority = TaskPriority.High;
                    break;
                case "Критический":
                    priority = TaskPriority.Critical;
                    break;
                default:
                    priority = TaskPriority.Low;
                    break;
            }

            taskManager?.AddTask(
                txtTitle.Text,
                txtDescription?.Text ?? "",
                dateTimePickerDueDate?.Value ?? DateTime.Now,
                priority
            );

            UpdateTaskList();

            // Очищаем поля
            txtTitle.Clear();
            txtDescription?.Clear();
            if (comboBoxPriority != null) comboBoxPriority.SelectedIndex = 0;
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (listBoxTasks?.SelectedItem != null && taskManager != null)
            {
                if (int.TryParse(listBoxTasks.SelectedItem.ToString().Split('.')[0], out int selectedId))
                {
                    taskManager.RemoveTask(selectedId);
                    UpdateTaskList();
                }
            }
        }

        private void btnComplete_Click(object? sender, EventArgs e)
        {
            if (listBoxTasks?.SelectedItem != null && taskManager != null)
            {
                if (int.TryParse(listBoxTasks.SelectedItem.ToString().Split('.')[0], out int selectedId))
                {
                    var task = taskManager.GetAllTasks()?.FirstOrDefault(t => t.Id == selectedId);
                    if (task != null)
                    {
                        task.IsCompleted = true;
                        taskManager.UpdateTask(task);
                        UpdateTaskList();
                    }
                }
            }
        }

        private void timerNotifications_Tick(object? sender, EventArgs e)
        {
            if (taskManager == null) return;

            var tasksToNotify = taskManager.GetTasksNeedingNotification() ?? new List<TaskItem>();
            foreach (var task in tasksToNotify)
            {
                string title = task?.Title ?? "(без названия)";
                MessageBox.Show($"Срок выполнения задачи '{title}' скоро истечет!", "Напоминание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}