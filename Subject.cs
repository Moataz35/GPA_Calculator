
namespace GPA_Calculator;

class Subject
{
    public string Name { get; }
    public int CreditHours { get; }
    public string Grade { get; }

    public Subject(string name, int creditHours, string grade)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Subject name cannot be empty.");
        }

        bool isValidSymbol = FcaiGradingSystem.IsValidGradeSymbol(grade);

        if (string.IsNullOrEmpty(grade) || !isValidSymbol)
        {
            throw new ArgumentException("Invalid grade symbol.");
        }

        Name = name;
        CreditHours = creditHours;
        Grade = grade;
    }


    public override string ToString()
    {
        return $"{StringHelper.QuoteIt(Name)} {CreditHours} {Grade}";
    }

    public static Subject Parse(string input)
    {
        var parts = StringHelper.SplitWithQuotaion(input, ' ');

        if (parts.Count != 3)
        {
            throw new ArgumentException();
        }

        string name = parts[0];
        int creditHours = int.Parse(parts[1]);
        string grade = parts[2];

        return new Subject(name, creditHours, grade);
    }
}
