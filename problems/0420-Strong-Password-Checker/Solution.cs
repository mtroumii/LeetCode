namespace LeetCode.P0420;

using System;
using System.Linq;

public class Solution
{
    enum enTypeOfDeleting { Lower, Upper, Digit }

   static  bool isStrong(string s)
    {
        if (s.Length < 6 || s.Length > 20) return false;
        if (s.Any(char.IsLower) && s.Any(char.IsDigit) && s.Any(char.IsUpper) && !containsTreeConsectifLettre(s)) return true;
        return false;
    }

    static bool containsTreeConsectifLettre(string s)
    {
        return getTriplicateLetter(s) != '\0';
    }

    static char getTriplicateLetter(string s)
    {
        int NumberOfTime = 0;
        char storedChar = s[0];
        foreach (char c in s)
        {
            if (storedChar == c)
            {
                NumberOfTime++;
                if (NumberOfTime == 3) return c;
            }
            else
            {
                NumberOfTime = 1;
                storedChar = c;
            }
        }
        return '\0';
    }

    static  bool isMissingLowerCase(string s) => !s.Any(char.IsLower);
    static bool isMissingUpperCase(string s) => !s.Any(char.IsUpper);
    static bool isMissingDigitCase(string s) => !s.Any(char.IsDigit);

    static string RemoveFirst(enTypeOfDeleting typeOfDeleting, string str)
    {
        int index = -1;
        switch (typeOfDeleting)
        {
            case enTypeOfDeleting.Lower:
                index = str.IndexOf(str.FirstOrDefault(char.IsLower));
                break;
            case enTypeOfDeleting.Upper:
                index = str.IndexOf(str.FirstOrDefault(char.IsUpper));
                break;
            case enTypeOfDeleting.Digit:
                index = str.IndexOf(str.FirstOrDefault(char.IsDigit));
                break;
        }
        // Si le type n'existe pas (que des symboles), on supprime le 1er caractère
        return str.Remove(index != -1 ? index : 0, 1);
    }

    public  static int StrongPasswordChecker(string password)
    {
        if (isStrong(password)) return 0;

        if (password.Length < 6)
        {
            char toAdd = isMissingLowerCase(password) ? 'a'
                       : isMissingUpperCase(password) ? 'A'
                       : isMissingDigitCase(password) ? '1'
                       : "bcdefg".First(c => !password.Contains(c)); // lettre absente du mot de passe

            // S'il y a une répétition, on insère au milieu pour la casser, sinon à la fin
            int index = password.Length;
            if (containsTreeConsectifLettre(password))
            {
                char letter = getTriplicateLetter(password);
                index = password.IndexOf(new string(letter, 3)) + 2;
            }

            return 1 + StrongPasswordChecker(password.Insert(index, toAdd.ToString()));
        }
        else if (password.Length > 20)
        {
            if (containsTreeConsectifLettre(password))
            {
                char letter = getTriplicateLetter(password);
                int index = password.IndexOf(new string(letter, 3));
                return 1 + StrongPasswordChecker(password.Remove(index, 1));
            }
            else
            {
                int LowerCount = password.Count(char.IsLower);
                int UpperCount = password.Count(char.IsUpper);
                int DigitCount = password.Count(char.IsDigit);

                string AfterRemove = LowerCount >= UpperCount
                    ? (LowerCount >= DigitCount ? RemoveFirst(enTypeOfDeleting.Lower, password) : RemoveFirst(enTypeOfDeleting.Digit, password))
                    : (UpperCount >= DigitCount ? RemoveFirst(enTypeOfDeleting.Upper, password) : RemoveFirst(enTypeOfDeleting.Digit, password));

                return 1 + StrongPasswordChecker(AfterRemove);
            }
        }
        else
        {
            char toAdd = isMissingLowerCase(password) ? 'a'
                       : isMissingUpperCase(password) ? 'A'
                       : isMissingDigitCase(password) ? '1'
                       : '\0';

            if (containsTreeConsectifLettre(password))
            {
                char letter = getTriplicateLetter(password);
                int index = password.IndexOf(new string(letter, 3)) + 2;

                if (toAdd == '\0')
                    toAdd = "xyz".First(c => c != letter &&
                            (index + 1 >= password.Length || c != password[index + 1]));

                password = password.Remove(index, 1).Insert(index, toAdd.ToString());
                return 1 + StrongPasswordChecker(password);
            }
            else
            {
                int LowerCount = password.Count(char.IsLower);
                int UpperCount = password.Count(char.IsUpper);
                int DigitCount = password.Count(char.IsDigit);
                int index;

                if (password.Any(c => !char.IsLetterOrDigit(c)))
                    index = password.IndexOf(password.First(c => !char.IsLetterOrDigit(c)));
                else if (LowerCount >= UpperCount && LowerCount >= DigitCount)
                    index = password.IndexOf(password.First(char.IsLower));
                else if (UpperCount >= DigitCount)
                    index = password.IndexOf(password.First(char.IsUpper));
                else
                    index = password.IndexOf(password.First(char.IsDigit));

                password = password.Remove(index, 1).Insert(index, toAdd.ToString());
                return 1 + StrongPasswordChecker(password);
            }
        }
    }
}