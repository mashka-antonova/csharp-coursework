
using System.Globalization;
using Core.Interfaces;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Presentation;

public class ConsoleMenu
{
    private readonly IUniversityFacade _facade;

    public ConsoleMenu(IUniversityFacade facade)
    {
        _facade = facade;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== UNIVERSITY DATABASE ===");
            Console.WriteLine("1. Студенты");
            Console.WriteLine("2. Группы");
            Console.WriteLine("3. Кураторы");
            Console.WriteLine("4. Аналитика");
            Console.WriteLine("0. Выход");

            int choice = ReadMenuChoice();

            switch (choice)
            {
                case 1:
                    RunSection("Студенты", HandleStudents);
                    break;
                case 2:
                    RunSection("Группы", HandleGroups);
                    break;
                case 3:
                    RunSection("Кураторы", HandleCurators);
                    break;
                case 4:
                    RunAnalytics();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private void RunSection(string title, Action<int> handler)
    {
        while (true)
        {
            Console.WriteLine($"\n=== {title} ===");
            Console.WriteLine("1. Добавить");
            Console.WriteLine("2. Найти по ID");
            Console.WriteLine("3. Показать всех");
            Console.WriteLine("4. Изменить");
            Console.WriteLine("5. Удалить");
            Console.WriteLine("0. Назад");

            int choice = ReadMenuChoice();

            if (choice == 0)
                return;

            if (choice < 1 || choice > 5)
            {
                Console.WriteLine("Неизвестная команда.");
                continue;
            }

            ExecuteSafely(() => handler(choice));
        }
    }

    private void HandleStudents(int choice)
    {
        switch (choice)
        {
            case 1:
                AddStudent();
                break;
            case 2:
                ShowStudent();
                break;
            case 3:
                ShowAllStudents();
                break;
            case 4:
                UpdateStudent();
                break;
            case 5:
                DeleteStudent();
                break;
        }
    }

    private void HandleGroups(int choice)
    {
        switch (choice)
        {
            case 1:
                AddGroup();
                break;
            case 2:
                ShowGroup();
                break;
            case 3:
                ShowAllGroups();
                break;
            case 4:
                UpdateGroup();
                break;
            case 5:
                DeleteGroup();
                break;
        }
    }

    private void HandleCurators(int choice)
    {
        switch (choice)
        {
            case 1:
                AddCurator();
                break;
            case 2:
                ShowCurator();
                break;
            case 3:
                ShowAllCurators();
                break;
            case 4:
                UpdateCurator();
                break;
            case 5:
                DeleteCurator();
                break;
        }
    }

    private void AddStudent()
    {
        var student = new Student
        {
            Name = ReadText("Имя: "),
            Age = ReadInt("Возраст: "),
            GroupId = ReadInt("ID группы: ")
        };

        var created = _facade.AddStudent(student);
        Console.WriteLine($"Студент создан. ID: {created.Id}");
    }

    private void ShowStudent()
    {
        int id = ReadInt("ID студента: ");
        var student = _facade.GetStudentById(id);

        if (student == null)
        {
            Console.WriteLine("Студент не найден.");
            return;
        }

        PrintStudent(student);
    }

    private void ShowAllStudents()
    {
        var students = _facade.GetAllStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("Список студентов пуст.");
            return;
        }

        foreach (var student in students)
            PrintStudent(student);
    }

    private void UpdateStudent()
    {
        int id = ReadInt("ID студента: ");

        if (_facade.GetStudentById(id) == null)
        {
            Console.WriteLine("Студент не найден.");
            return;
        }

        var student = new Student
        {
            Id = id,
            Name = ReadText("Новое имя: "),
            Age = ReadInt("Новый возраст: "),
            GroupId = ReadInt("Новый ID группы: ")
        };

        bool updated = _facade.UpdateStudent(student);
        Console.WriteLine(updated ? "Студент изменён." : "Студент не найден.");
    }

    private void DeleteStudent()
    {
        int id = ReadInt("ID студента: ");
        bool deleted = _facade.DeleteStudent(id);

        Console.WriteLine(deleted ? "Студент удалён." : "Студент не найден.");
    }

    private void AddGroup()
    {
        var group = new Group
        {
            Name = ReadText("Название группы: "),
            CreationDate = ReadDate("Дата создания (гггг-мм-дд): ")
        };

        var created = _facade.AddGroup(group);
        Console.WriteLine($"Группа создана. ID: {created.Id}");
    }

    private void ShowGroup()
    {
        int id = ReadInt("ID группы: ");
        var group = _facade.GetGroupById(id);

        if (group == null)
        {
            Console.WriteLine("Группа не найдена.");
            return;
        }

        PrintGroup(group);
    }

    private void ShowAllGroups()
    {
        var groups = _facade.GetAllGroups();

        if (groups.Count == 0)
        {
            Console.WriteLine("Список групп пуст.");
            return;
        }

        foreach (var group in groups)
            PrintGroup(group);
    }

    private void UpdateGroup()
    {
        int id = ReadInt("ID группы: ");

        if (_facade.GetGroupById(id) == null)
        {
            Console.WriteLine("Группа не найдена.");
            return;
        }

        var group = new Group
        {
            Id = id,
            Name = ReadText("Новое название: "),
            CreationDate = ReadDate("Новая дата (гггг-мм-дд): ")
        };

        bool updated = _facade.UpdateGroup(group);
        Console.WriteLine(updated ? "Группа изменена." : "Группа не найдена.");
    }

    private void DeleteGroup()
    {
        int id = ReadInt("ID группы: ");
        bool deleted = _facade.DeleteGroup(id);

        Console.WriteLine(deleted ? "Группа удалена." : "Группа не найдена.");
    }

    private void AddCurator()
    {
        var curator = new Curator
        {
            Name = ReadText("Имя куратора: "),
            Email = ReadText("Email: "),
            GroupId = ReadInt("ID группы: ")
        };

        var created = _facade.AddCurator(curator);
        Console.WriteLine($"Куратор создан. ID: {created.Id}");
    }

    private void ShowCurator()
    {
        int id = ReadInt("ID куратора: ");
        var curator = _facade.GetCuratorById(id);

        if (curator == null)
        {
            Console.WriteLine("Куратор не найден.");
            return;
        }

        PrintCurator(curator);
    }

    private void ShowAllCurators()
    {
        var curators = _facade.GetAllCurators();

        if (curators.Count == 0)
        {
            Console.WriteLine("Список кураторов пуст.");
            return;
        }

        foreach (var curator in curators)
            PrintCurator(curator);
    }

    private void UpdateCurator()
    {
        int id = ReadInt("ID куратора: ");

        if (_facade.GetCuratorById(id) == null)
        {
            Console.WriteLine("Куратор не найден.");
            return;
        }

        var curator = new Curator
        {
            Id = id,
            Name = ReadText("Новое имя: "),
            Email = ReadText("Новый Email: "),
            GroupId = ReadInt("Новый ID группы: ")
        };

        bool updated = _facade.UpdateCurator(curator);
        Console.WriteLine(updated ? "Куратор изменён." : "Куратор не найден.");
    }

    private void DeleteCurator()
    {
        int id = ReadInt("ID куратора: ");
        bool deleted = _facade.DeleteCurator(id);

        Console.WriteLine(deleted ? "Куратор удалён." : "Куратор не найден.");
    }

    private void RunAnalytics()
    {
        while (true)
        {
            Console.WriteLine("\n=== Аналитика ===");
            Console.WriteLine("1. Количество студентов в группе");
            Console.WriteLine("2. Имя куратора студента");
            Console.WriteLine("3. Средний возраст студентов группы куратора");
            Console.WriteLine("0. Назад");

            int choice = ReadMenuChoice();

            if (choice == 0)
                return;

            switch (choice)
            {
                case 1:
                    ExecuteSafely(ShowStudentCount);
                    break;
                case 2:
                    ExecuteSafely(ShowCuratorName);
                    break;
                case 3:
                    ExecuteSafely(ShowAverageAge);
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private void ShowStudentCount()
    {
        int groupId = ReadInt("ID группы: ");
        int count = _facade.GetStudentCountByGroupId(groupId);

        Console.WriteLine($"Количество студентов: {count}");
    }

    private void ShowCuratorName()
    {
        int studentId = ReadInt("ID студента: ");
        string? name = _facade.GetCuratorNameByStudentId(studentId);

        Console.WriteLine(name == null
            ? "Куратор не найден."
            : $"Имя куратора: {name}");
    }

    private void ShowAverageAge()
    {
        int curatorId = ReadInt("ID куратора: ");
        double? age = _facade.GetAverageAgeByCuratorId(curatorId);

        Console.WriteLine(age.HasValue
            ? $"Средний возраст: {age.Value:F2}"
            : "В группе нет студентов.");
    }

    private static void PrintStudent(Student student)
    {
        Console.WriteLine(
            $"ID: {student.Id}, Имя: {student.Name}, " +
            $"Возраст: {student.Age}, Группа: {student.GroupId}");
    }

    private static void PrintGroup(Group group)
    {
        Console.WriteLine(
            $"ID: {group.Id}, Название: {group.Name}, " +
            $"Дата создания: {group.CreationDate:yyyy-MM-dd}");
    }

    private static void PrintCurator(Curator curator)
    {
        Console.WriteLine(
            $"ID: {curator.Id}, Имя: {curator.Name}, " +
            $"Email: {curator.Email}, Группа: {curator.GroupId}");
    }

    private static int ReadMenuChoice()
    {
        Console.Write("Выберите действие: ");

        return int.TryParse(Console.ReadLine(), out int choice)
            ? choice
            : -1;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Введите целое число.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Введите дату в формате гггг-мм-дд.");
        }
    }

    private static void ExecuteSafely(Action action)
    {
        try
        {
            action();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка данных: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Операция запрещена: {ex.Message}");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine(
                "Не удалось сохранить изменения. Проверьте связи между записями.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка выполнения операции: {ex.Message}");
        }
    }
}

