using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GPA_Calculator;

class Semester
{
    public string Name { get; private set; }
    public int CreditHours { get; private set; }
    public float GPA { get; private set; }
    private List<Subject> subjects = new List<Subject>();

    public Semester(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Semseter name cannot be empty.");
        }
        Name = name;
    }

    public Semester(string name, int creditHours, float gpa)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Semseter name cannot be empty.");
        }
        Name = name;

        CreditHours = creditHours;

        if (gpa > 4.0f || gpa < 0)
        {
            throw new ArgumentException("Invalid GPA.");
        }
        GPA = gpa;
    }

    public ReadOnlyCollection<Subject> GetSubjects()
    {
        return subjects.AsReadOnly();
    }

    public void AddSubject(Subject subject)
    {
        subjects.Add(subject);
        GPA = GpaCalculator.CalculateSemesterNewGPA(GPA, CreditHours, subject.Grade, subject.CreditHours);
        CreditHours += subject.CreditHours;
    }

    public override string ToString()
    {
        string result = $"{StringHelper.QuoteIt(Name)} {CreditHours} {GPA} {subjects.Count}\n";
        foreach (Subject subject in subjects)
        {
            result += $"{subject.ToString()}\n";
        }
        return result;
    }

    public static Semester Parse(string[] lines)
    {
        var header = StringHelper.SplitWithQuotaion(lines[0], ' ');

        if (header.Count != 4)
        {
            throw new ArgumentException();
        }

        string name = header[0];
        int creditHours = int.Parse(header[1]);
        float gpa = float.Parse(header[2]);
        int nOfSubjects = int.Parse(header[3]);

        Semester newSemester = new Semester(name);

        for (int i = 1; i < lines.Length && i <= nOfSubjects; i++)
        {
            Subject newSubject = Subject.Parse(lines[i]);
            newSemester.AddSubject(newSubject);
        }

        return newSemester;
    }
}