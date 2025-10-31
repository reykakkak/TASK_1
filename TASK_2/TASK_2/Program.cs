using System;
using Microsoft.Data.Sqlite;
using Spectre.Console;

class Program
{
    static string connStr = "Data Source=project_tasks.db";

    static void Main()
    {
        CreateDB();

        while (true)
        {
            // Меню через цифры
            Console.WriteLine("\n===== Меню =====");
            Console.WriteLine("1. Добавить проект");
            Console.WriteLine("2. Добавить сотрудника");
            Console.WriteLine("3. Добавить задачу");
            Console.WriteLine("4. Назначить задачу");
            Console.WriteLine("5. Просмотреть проекты и задачи");
            Console.WriteLine("6. Сгенерировать отчет");
            Console.WriteLine("0. Выход");

            int choice = ReadInt("Выберите пункт: ");

            if (choice == 0) break;
            if (choice == 1) AddProject();
            if (choice == 2) AddEmployee();
            if (choice == 3) AddTask();
            if (choice == 4) AssignTask();
            if (choice == 5) ShowProjectsTasks();
            if (choice == 6) Report();
        }
    }

    static void CreateDB()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();

        var sql = @"CREATE TABLE IF NOT EXISTS Projects(Id INTEGER PRIMARY KEY, Name TEXT);
                    CREATE TABLE IF NOT EXISTS Employees(Id INTEGER PRIMARY KEY, Name TEXT);
                    CREATE TABLE IF NOT EXISTS Tasks(Id INTEGER PRIMARY KEY, ProjectId INTEGER, EmployeeId INTEGER, Name TEXT, Status TEXT DEFAULT 'Новая');";

        foreach (var s in sql.Split(';'))
        {
            if (string.IsNullOrWhiteSpace(s)) continue;
            using var cmd = new SqliteCommand(s, c);
            cmd.ExecuteNonQuery();
        }
    }

    static void AddProject()
    {
        string name = AnsiConsole.Ask<string>("Название проекта:");
        if (string.IsNullOrWhiteSpace(name)) return;

        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("INSERT INTO Projects(Name) VALUES(@n)", c);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.ExecuteNonQuery();
        AnsiConsole.MarkupLine("[green]Проект добавлен[/]");
    }

    static void AddEmployee()
    {
        string name = AnsiConsole.Ask<string>("Имя сотрудника:");
        if (string.IsNullOrWhiteSpace(name)) return;

        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("INSERT INTO Employees(Name) VALUES(@n)", c);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.ExecuteNonQuery();
        AnsiConsole.MarkupLine("[green]Сотрудник добавлен[/]");
    }

    static void AddTask()
    {
        ShowProjects();
        int pid = ReadInt("ID проекта:");
        string name = AnsiConsole.Ask<string>("Название задачи:");
        if (string.IsNullOrWhiteSpace(name)) return;

        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("INSERT INTO Tasks(ProjectId, Name) VALUES(@p,@n)", c);
        cmd.Parameters.AddWithValue("@p", pid);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.ExecuteNonQuery();
        AnsiConsole.MarkupLine("[green]Задача добавлена[/]");
    }

    static void AssignTask()
    {
        ShowTasks();
        int tid = ReadInt("ID задачи:");
        ShowEmployees();
        int eid = ReadInt("ID сотрудника:");

        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("UPDATE Tasks SET EmployeeId=@e, Status='В работе' WHERE Id=@t", c);
        cmd.Parameters.AddWithValue("@e", eid);
        cmd.Parameters.AddWithValue("@t", tid);
        cmd.ExecuteNonQuery();
        AnsiConsole.MarkupLine("[green]Задача назначена[/]");
    }

    static void ShowProjects()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("SELECT Id, Name FROM Projects", c);
        using var r = cmd.ExecuteReader();

        var t = new Table().Border(TableBorder.Rounded);
        t.AddColumn("ID"); t.AddColumn("Проект");

        while (r.Read())
            t.AddRow(r.GetInt32(0).ToString(), r.GetString(1));

        AnsiConsole.Write(t);
    }

    static void ShowEmployees()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("SELECT Id, Name FROM Employees", c);
        using var r = cmd.ExecuteReader();

        var t = new Table().Border(TableBorder.Rounded);
        t.AddColumn("ID"); t.AddColumn("Сотрудник");

        while (r.Read())
            t.AddRow(r.GetInt32(0).ToString(), r.GetString(1));

        AnsiConsole.Write(t);
    }

    static void ShowTasks()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand(
            @"SELECT t.Id, t.Name, t.Status, p.Name, e.Name 
              FROM Tasks t 
              LEFT JOIN Projects p ON t.ProjectId=p.Id 
              LEFT JOIN Employees e ON t.EmployeeId=e.Id", c);
        using var r = cmd.ExecuteReader();

        var t = new Table().Border(TableBorder.Rounded);
        t.AddColumn("ID"); t.AddColumn("Задача"); t.AddColumn("Статус"); t.AddColumn("Проект"); t.AddColumn("Исполнитель");

        while (r.Read())
        {
            string eName = r.IsDBNull(4) ? "Не назначен" : r.GetString(4);
            t.AddRow(r.GetInt32(0).ToString(), r.GetString(1), r.GetString(2), r.GetString(3), eName);
        }

        AnsiConsole.Write(t);
    }

    static void ShowProjectsTasks()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand("SELECT Id, Name FROM Projects", c);
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            int pid = r.GetInt32(0);
            AnsiConsole.MarkupLine($"\n[bold yellow]Проект:[/] {r.GetString(1)}");

            var tCmd = new SqliteCommand("SELECT t.Id,t.Name,t.Status,e.Name FROM Tasks t LEFT JOIN Employees e ON t.EmployeeId=e.Id WHERE t.ProjectId=@p", c);
            tCmd.Parameters.AddWithValue("@p", pid);
            using var tR = tCmd.ExecuteReader();

            var table = new Table().Border(TableBorder.Rounded);
            table.AddColumn("ID"); table.AddColumn("Задача"); table.AddColumn("Исполнитель"); table.AddColumn("Статус");

            while (tR.Read())
            {
                string eName = tR.IsDBNull(3) ? "Не назначен" : tR.GetString(3);
                table.AddRow(tR.GetInt32(0).ToString(), tR.GetString(1), eName, tR.GetString(2));
            }
            AnsiConsole.Write(table);
        }
    }

    static void Report()
    {
        using var c = new SqliteConnection(connStr);
        c.Open();
        var cmd = new SqliteCommand(@"SELECT p.Name, t.Name, t.Status, e.Name 
                                      FROM Tasks t 
                                      LEFT JOIN Projects p ON t.ProjectId=p.Id 
                                      LEFT JOIN Employees e ON t.EmployeeId=e.Id
                                      ORDER BY p.Name", c);
        using var r = cmd.ExecuteReader();

        var t = new Table().Border(TableBorder.Rounded);
        t.AddColumn("Проект"); t.AddColumn("Задача"); t.AddColumn("Исполнитель"); t.AddColumn("Статус");

        while (r.Read())
        {
            string eName = r.IsDBNull(3) ? "Не назначен" : r.GetString(3);
            t.AddRow(r.GetString(0), r.GetString(1), eName, r.GetString(2));
        }

        AnsiConsole.MarkupLine("\n[bold green]=== Отчет ===[/]");
        AnsiConsole.Write(t);
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine() ?? "";
            if (int.TryParse(s, out int val)) return val;
            Console.WriteLine("Неверное число! Попробуйте снова.");
        }
    }
}