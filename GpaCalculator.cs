

using System.Collections.ObjectModel;

namespace GPA_Calculator;

class GpaCalculator
{
    public static float CalculateGPA(ReadOnlyCollection<Subject> subjects)
    {
        float QualityPoints = 0.0f, TotalCreditHours = 0.0f;

        foreach (Subject subject in subjects)
        {
            float GradePoints = FcaiGradingSystem.GetGradePoints(subject.Grade);
            QualityPoints += subject.CreditHours * GradePoints;
            TotalCreditHours += subject.CreditHours;
        }

        if (TotalCreditHours == 0) return 0.0f;

        float GPA = QualityPoints / TotalCreditHours;
        return GPA;
    }

    public static float CalculateGPA(ReadOnlyCollection<Semester> semesters)
    {
        float TotalQualityPoints = 0.0f, TotalCreditHours = 0.0f;

        foreach (Semester semester in semesters)
        {
            TotalQualityPoints += semester.CreditHours * semester.GPA;

            TotalCreditHours += semester.CreditHours;
        }

        if (TotalCreditHours == 0)
        {
            return 0.0f;
        }

        float gpa = TotalQualityPoints / TotalCreditHours;
        return gpa;
    }

    public static float CalculateCumulativeGPA(float oldGPA, int oldCreditHours, float newGPA, int newCreditHours)
    {
        float currentQualityPoints = oldGPA * oldCreditHours;
        float newQualityPoints = newGPA * newCreditHours;

        float totalQualityPoints = currentQualityPoints + newQualityPoints;
        int totalCreditHours = oldCreditHours + newCreditHours;

        if (totalCreditHours == 0) return 0;

        float cumulativeGPA = totalQualityPoints / totalCreditHours;
        return cumulativeGPA;
    }

    public static float CalculateSemesterNewGPA(float semesterGPA, int semesterCreditHours, string newSubjectGrade, int newSubjectCreditHours)
    {
        float currentQualityPoints = semesterGPA * semesterCreditHours;
        float newQualityPoints = FcaiGradingSystem.GetGradePoints(newSubjectGrade) * newSubjectCreditHours;

        float totalQualityPoints = currentQualityPoints + newQualityPoints;
        int totalCreditHours = semesterCreditHours + newSubjectCreditHours;

        if (totalCreditHours == 0) return 0;

        float newGPA = totalQualityPoints / totalCreditHours;
        return newGPA;
    }
}