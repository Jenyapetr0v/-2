using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Student
{
    // Приватні поля
    private string firstName;
    private string lastName;
    private int age;
    private string studentID; // Тільки для читання
    private List<double> grades;

    // Властивості
    public string FirstName
    {
        get { return firstName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ім'я не може бути порожнім!");
            if (value.Any(char.IsDigit))
                throw new ArgumentException("Ім'я не може містити цифри!");
            firstName = value;
        }
    }

    public string LastName
    {
        get { return lastName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Прізвище не може бути порожнім!");
            if (value.Any(char.IsDigit))
                throw new ArgumentException("Прізвище не може містити цифри!");
            lastName = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 16 || value > 100)
                throw new ArgumentException("Вік повинен бути від 16 до 100 років!");
            age = value;
        }
    }

    public string StudentID
    {
        get { return studentID; } // тільки читання
    }

    // Конструктори
    public Student()
    {
        firstName = "";
        lastName = "";
        age = 0;
        studentID = "";
        grades = new List<double>();
    }

    public Student(string firstName, string lastName, int age, string studentID)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        this.studentID = studentID;
        grades = new List<double>();
    }

    public Student(Student other)
    {
        FirstName = other.FirstName;
        LastName = other.LastName;
        Age = other.Age;
        studentID = other.studentID;
        grades = new List<double>(other.grades);
    }

    // Методи
    public void AddGrade(double grade)
    {
        if (grade < 0 || grade > 100)
            throw new ArgumentException("Оцінка повинна бути від 0 до 100!");
        grades.Add(grade);
    }

    public double GetAverageGrade()
    {
        if (grades.Count == 0) return 0;
        return grades.Average();
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Ім'я: {FirstName} {LastName}");
        Console.WriteLine($"Вік: {Age}");
        Console.WriteLine($"Номер студентського квитка: {StudentID}");
        Console.WriteLine($"Середня оцінка: {GetAverageGrade():F2}");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введіть ім'я: ");
            string firstName = ReadValidString("Ім'я не може бути порожнім або містити цифри!");

            Console.Write("Введіть прізвище: ");
            string lastName = ReadValidString("Прізвище не може бути порожнім або містити цифри!");

            Console.Write("Введіть вік: ");
            int age = ReadValidInt(16, 100, "Вік повинен бути від 16 до 100!");

            Console.Write("Введіть номер студентського квитка: ");
            string studentID = Console.ReadLine();

            Student student = new Student(firstName, lastName, age, studentID);

            // Введення оцінок з перевіркою
            List<double> grades = ReadGrades();
            foreach (double g in grades)
            {
                student.AddGrade(g);
            }

            Console.WriteLine("\nІнформація про студента:");
            student.PrintInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    // Допоміжні методи
    static string ReadValidString(string errorMessage)
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && !input.Any(char.IsDigit))
                return input;
            Console.WriteLine(errorMessage);
            Console.Write("Спробуйте ще раз: ");
        }
    }

    static int ReadValidInt(int min, int max, string errorMessage)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine(errorMessage);
            Console.Write("Спробуйте ще раз: ");
        }
    }

    static List<double> ReadGrades()
    {
        while (true)
        {
            Console.Write("Введіть оцінки: ");
            string input = Console.ReadLine();

            // Роздільники: пробіл, кома, крапка, крапка з комою, тире
            char[] separators = { ' ', ',', ';', '.', '-' };

            string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            List<double> grades = new List<double>();
            bool allValid = true;

            foreach (string p in parts)
            {
                // допускаємо як "4.5", так і "4,5"
                string normalized = p.Replace(',', '.');

                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double g) && g >= 0 && g <= 100)
                {
                    grades.Add(g);
                }
                else
                {
                    Console.WriteLine($"Помилка: \"{p}\" не є коректною оцінкою (0–100). Введіть усі оцінки ще раз.");
                    allValid = false;
                    break;
                }
            }

            if (allValid) return grades;
        }
    }
}
