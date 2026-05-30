using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GPA_Calculator;

class GpaCalculatorApp : IDisposable
{
    private List<Semester> semesters = new List<Semester>();
    private float LastSemesterGPA;
    private float CumulativeGPA;
    private int TotalCreditHours;
    private Stack<Action> screens = new Stack<Action>();

    private string dataDirectory = @"Semesters\";

    public GpaCalculatorApp()
    {
        string[] fileNames = Directory.GetFiles(dataDirectory, "*.txt");
        foreach (string fileName in fileNames)
        {
            string[] lines = File.ReadAllLines(fileName);
            Semester newSemester = Semester.Parse(lines);
            AddSemester(newSemester);
        }
    }
    public void Dispose()
    {
        for (int i = 0; i < semesters.Count; i++)
        {
            string fileName = $"Semester{i + 1}.txt";
            string filePath = Path.Combine(dataDirectory, fileName);
            File.WriteAllText(filePath, semesters[i].ToString());
        }
    }

    public void Run()
    {
        screens.Push(this.showMainScreen);

        while (screens.Count > 0)
        {
            Action topScreenFunction = screens.Peek();
            topScreenFunction();
        }

        Console.WriteLine("See you soon. Press Enter to exit the app.");
        Console.ReadLine();
    }

    private void AddSemester(string semesterName)
    {
        Semester semester = new Semester(semesterName);
        semesters.Add(semester);       
    }

    private void AddSemester(Semester newSemester)
    {
        if (newSemester == null)
        {
            return;
        }
        semesters.Add(newSemester);
        LastSemesterGPA = newSemester.GPA;
        CumulativeGPA = GpaCalculator.CalculateCumulativeGPA(CumulativeGPA, TotalCreditHours, newSemester.GPA, newSemester.CreditHours);
        TotalCreditHours += newSemester.CreditHours;
    }

    private bool AddSubject(string semesterName, string subjectName, int creditHours, string grade)
    {
        Subject newSubject = new Subject(subjectName, creditHours, grade);

        for (int i = 0; i < semesters.Count; i++)
        {
            Semester semester = semesters[i];

            if (semester.Name == semesterName)
            {
                semester.AddSubject(newSubject);

                float gradePoints = FcaiGradingSystem.GetGradePoints(grade);
                CumulativeGPA = GpaCalculator.CalculateCumulativeGPA(CumulativeGPA, TotalCreditHours, gradePoints, creditHours);

                TotalCreditHours += creditHours;

                if (i == semesters.Count - 1) 
                {
                    LastSemesterGPA = semester.GPA;
                }
                return true;
            }
        }

        return false;
    }

    // Get an Int32 from the user represents his choice in a specific range [begin, end].
    private int ReadUserChoice(int begin, int end)
    {
        Console.Write("Your choice: ");
        string userInput = Console.ReadLine();
        int result = -1;

        while (!int.TryParse(userInput, out result) || !(result >= begin && result <= end))
        {
            Console.WriteLine("Invalid choice. Try again.");
            Console.Write("Your choice: ");
            userInput = Console.ReadLine();
        }

        return result;
    }

    private void showGpaInfo()
    {
        Console.Clear();
        Console.WriteLine($"Cumulative GPA: {CumulativeGPA:F2}");
        Console.WriteLine($"Last Semester GPA: {LastSemesterGPA:F2}");
    }

    private void showMainScreen()
    {
        showGpaInfo();

        string[] choices = {
            "Add semester",
            "Exit"
        };
        for (int i = 0; i < choices.Length; i++)
        {
            Console.Write($"{i}. ");
            Console.WriteLine(choices[i]);
        }

        int choice = ReadUserChoice(0, choices.Length - 1);

        if (choices[choice] == "Add semester")
        {
            screens.Push(this.showAddSemesterScreen);
        }
        else {
            screens.Pop();
        }
    }

    private void showAddSemesterScreen()
    {
        showGpaInfo();
        Console.Write("Semester Name: ");
        string semesterName = Console.ReadLine();

        while (string.IsNullOrEmpty(semesterName)) {
            semesterName = Console.ReadLine();
        }

        AddSemester(semesterName);

        screens.Pop();
        screens.Push(
            () => {
                this.showEditSemesterScreen(semesterName);
            }    
        );
    }

    private void showEditSemesterScreen(string semesterName)
    {
        showGpaInfo();
        Console.WriteLine($"Semester Name: {semesterName}");

        string[] choices = {
            "Add subject",
            "Return"
        };
        for (int i = 0; i < choices.Length; i++)
        {
            Console.Write($"{i}. ");
            Console.WriteLine(choices[i]);
        }

        int choice = ReadUserChoice(0, choices.Length - 1);

        if (choices[choice] == "Add subject")
        {
            screens.Push(
                () =>
                {
                    this.showAddSubjectScreen(semesterName);
                }
            );
        }
        else {
            screens.Pop();
        }
    }

    private void showAddSubjectScreen(string semesterName)
    {
        Console.Write("Subject Name: ");
        string subjectName = Console.ReadLine();

        while (string.IsNullOrEmpty(subjectName))
        {
            Console.WriteLine("The subject name must be non-empty.");
            Console.Write("Subject Name: ");
            subjectName = Console.ReadLine();
        }

        Console.Write("Credit Hours: ");
        string hoursInput = Console.ReadLine();

        int hours = -1;
        while (!int.TryParse(hoursInput, out hours) || !(hours >= 0 && hours <= 6))
        {
            Console.WriteLine("Invalid number of hours. Try again.");
            Console.Write("Credit Hours: ");
            hoursInput = Console.ReadLine();
        }


        Console.Write("Grade: ");
        string grade = Console.ReadLine();

        while (!FcaiGradingSystem.IsValidGradeSymbol(grade))
        {
            Console.WriteLine("Invalid grade symbol. Try again.");
            Console.Write("Grade: ");
            grade = Console.ReadLine();
        }

        AddSubject(semesterName, subjectName, hours, grade);

        screens.Pop();
    }
}
