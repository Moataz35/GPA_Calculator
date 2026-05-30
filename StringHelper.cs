using System;
using System.Collections.Generic;

class StringHelper
{
    public static List<string> SplitWithQuotaion(string str, char separator = ' ')
    {
        List<string> words = new List<string>();

        string current = "";
        bool isQuotation = false;

        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] != separator)
            {
                current += str[i];

                if (str[i] == '"')
                {
                    isQuotation = !isQuotation;
                }
            }
            else
            {
                if (isQuotation)
                {
                    current += str[i];
                }
                else if (!string.IsNullOrEmpty(current) && !isQuotation)
                {
                    words.Add(current);
                    current = "";
                }
            }

            if (i == str.Length - 1 && !string.IsNullOrEmpty(current))
            {
                words.Add(current);
            }
        }

        return words;
    }

    public static bool IsQuoted(string str)
    {
        return !string.IsNullOrEmpty(str) && str.Length >= 2 && str[0] == '"' && str[str.Length - 1] == '"';
    }

    public static string QuoteIt(string str, bool forceQuotation = false)
    {
        if (IsQuoted(str) && !forceQuotation)
        {
            return str;
        }
        string result = $"\"{str}\"";
        return result;
    }
}
