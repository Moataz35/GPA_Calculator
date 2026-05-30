

namespace GPA_Calculator; 

class FcaiGradingSystem
{
    private static Dictionary<string, float> GradePoints = new Dictionary<string, float>()
    {
        {"A+", 4.0F}, {"A", 3.7F}, {"A-", 3.4F},
        {"B+", 3.2F}, {"B", 3.0F}, {"B-", 2.8F},
        {"C+", 2.6F}, {"C", 2.4F}, {"C-", 2.2F},
        {"D+", 2.0F}, {"D", 1.5F}, {"D-", 1.0F},
        {"F", 0.0F}
    };

    public static bool IsValidGradeSymbol(string symbol)
    {
        if (string.IsNullOrEmpty(symbol))
        {
            return false;
        }

        bool isFound = GradePoints.ContainsKey(symbol);
        return isFound;
    }

    public static float GetGradePoints(string grade)
    {
        if (!IsValidGradeSymbol(grade))
        {
            throw new ArgumentException("Invalid grade symbol");
        }

        float points = GradePoints[grade];
        return points;
    }
}