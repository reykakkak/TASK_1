using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

// Класс студента
public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Group { get; set; }
    public double AverageGrade { get; set; }

    public override string ToString()
    {
        return $"ID: {Id}, {FirstName} {LastName}, Возраст: {Age}, Группа: {Group}, Средний балл: {AverageGrade:F2}";
    }
}

// Интерфейс для хранения данных
public interface IStudentRepository
{
    void AddStudent(Student student);
    void RemoveStudent(int id);
    void UpdateStudent(Student student);
    Student GetStudent(int id);
    List<Student> GetAllStudents();
    void SaveToFile(string filePath);
    void LoadFromFile(string filePath);
}

// Реализация репозитория
public class StudentRepository : IStudentRepository
{
    private List<Student> students;
    private int nextId = 1;

    public StudentRepository()
    {
        students = new List<Student>();
    }

    public void AddStudent(Student student)
    {
        student.Id = nextId++;
        students.Add(student);
    }

    public void RemoveStudent(int id)
    {
        students.RemoveAll(s => s.Id == id);
    }

    public void UpdateStudent(Student student)
    {
        var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);
        if (existingStudent != null)
        {
            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Age = student.Age;
            existingStudent.Group = student.Group;
            existingStudent.AverageGrade = student.AverageGrade;
        }
    }

    public Student GetStudent(int id)
    {
        return students.FirstOrDefault(s => s.Id == id);
    }

    public List<Student> GetAllStudents()
    {
        return new List<Student>(students);
    }

    public void SaveToFile(string filePath)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(students, options);
        File.WriteAllText(filePath, json);
    }

    public void LoadFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            nextId = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
        }
    }
}

// Сервис для операций со студентами
public class StudentService
{
    private readonly IStudentRepository repository;

    public StudentService(IStudentRepository repo)
    {
        repository = repo;
    }

    public void AddStudent(string firstName, string lastName, int age, string group, double averageGrade)
    {
        var student = new Student
        {
            FirstName = firstName,
            LastName = lastName,
            Age = age,
            Group = group,
            AverageGrade = averageGrade
        };
        repository.AddStudent(student);
    }

    public List<Student> SearchStudents(string keyword)
    {
        return repository.GetAllStudents()
            .Where(s => s.FirstName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                       s.LastName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                       s.Group.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Student> SortStudents(string criterion, bool ascending = true)
    {
        var students = repository.GetAllStudents();

        return criterion.ToLower() switch
        {
            "имя" => ascending ? students.OrderBy(s => s.FirstName).ToList() : students.OrderByDescending(s => s.FirstName).ToList(),
            "фамилия" => ascending ? students.OrderBy(s => s.LastName).ToList() : students.OrderByDescending(s => s.LastName).ToList(),
            "возраст" => ascending ? students.OrderBy(s => s.Age).ToList() : students.OrderByDescending(s => s.Age).ToList(),
            "группа" => ascending ? students.OrderBy(s => s.Group).ToList() : students.OrderByDescending(s => s.Group).ToList(),
            "балл" => ascending ? students.OrderBy(s => s.AverageGrade).ToList() : students.OrderByDescending(s => s.AverageGrade).ToList(),
            _ => students
        };
    }
}

// Основной класс приложения
public class StudentManagementApp
{
    private readonly StudentService studentService;
    private readonly IStudentRepository repository;

    public StudentManagementApp()
    {
        repository = new StudentRepository();
        studentService = new StudentService(repository);
    }

    public void Run()
    {
        repository.LoadFromFile("students.json");

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Система управления студентами ===");
            Console.WriteLine("1. Добавить студента");
            Console.WriteLine("2. Удалить студента");
            Console.WriteLine("3. Редактировать студента");
            Console.WriteLine("4. Показать всех студентов");
            Console.WriteLine("5. Поиск студентов");
            Console.WriteLine("6. Сортировка студентов");
            Console.WriteLine("7. Сохранить данные");
            Console.WriteLine("8. Выход");
            Console.Write("Выберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    RemoveStudent();
                    break;
                case "3":
                    EditStudent();
                    break;
                case "4":
                    ShowAllStudents();
                    break;
                case "5":
                    SearchStudents();
                    break;
                case "6":
                    SortStudents();
                    break;
                case "7":
                    repository.SaveToFile("students.json");
                    Console.WriteLine("Данные сохранены!");
                    break;
                case "8":
                    repository.SaveToFile("students.json");
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    private void AddStudent()
    {
        Console.Write("Имя: ");
        string firstName = Console.ReadLine();
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine();
        Console.Write("Возраст: ");
        int age = int.Parse(Console.ReadLine());
        Console.Write("Группа: ");
        string group = Console.ReadLine();
        Console.Write("Средний балл: ");
        double grade = double.Parse(Console.ReadLine());

        studentService.AddStudent(firstName, lastName, age, group, grade);
        Console.WriteLine("Студент добавлен!");
    }

    private void RemoveStudent()
    {
        ShowAllStudents();
        Console.Write("Введите ID студента для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            repository.RemoveStudent(id);
            Console.WriteLine("Студент удален!");
        }
    }

    private void EditStudent()
    {
        ShowAllStudents();
        Console.Write("Введите ID студента для редактирования: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var student = repository.GetStudent(id);
            if (student != null)
            {
                Console.Write($"Имя ({student.FirstName}): ");
                student.FirstName = Console.ReadLine();
                Console.Write($"Фамилия ({student.LastName}): ");
                student.LastName = Console.ReadLine();
                Console.Write($"Возраст ({student.Age}): ");
                student.Age = int.Parse(Console.ReadLine());
                Console.Write($"Группа ({student.Group}): ");
                student.Group = Console.ReadLine();
                Console.Write($"Средний балл ({student.AverageGrade}): ");
                student.AverageGrade = double.Parse(Console.ReadLine());

                repository.UpdateStudent(student);
                Console.WriteLine("Данные обновлены!");
            }
        }
    }

    private void ShowAllStudents()
    {
        var students = repository.GetAllStudents();
        Console.WriteLine("\n=== Список студентов ===");
        foreach (var student in students)
        {
            Console.WriteLine(student);
        }
    }

    private void SearchStudents()
    {
        Console.Write("Введите ключевое слово для поиска: ");
        string keyword = Console.ReadLine();
        var results = studentService.SearchStudents(keyword);

        Console.WriteLine("\n=== Результаты поиска ===");
        foreach (var student in results)
        {
            Console.WriteLine(student);
        }
    }

    private void SortStudents()
    {
        Console.WriteLine("Критерии сортировки: имя, фамилия, возраст, группа, балл");
        Console.Write("Введите критерий: ");
        string criterion = Console.ReadLine();

        var sorted = studentService.SortStudents(criterion);
        Console.WriteLine("\n=== Отсортированный список ===");
        foreach (var student in sorted)
        {
            Console.WriteLine(student);
        }
    }
}

// Запуск приложения
class Program
{
    static void Main(string[] args)
    {
        var app = new StudentManagementApp();
        app.Run();
    }
}