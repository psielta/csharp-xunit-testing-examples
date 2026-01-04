namespace Palindrome.Services;

/// <summary>
/// Provides methods to check if a number is a palindrome.
/// </summary>
public static class PalindromeService
{
    /// <summary>
    /// Determines whether the specified integer is a palindrome.
    /// A palindrome is a number that reads the same backward as forward.
    /// </summary>
    /// <param name="x">The integer to check.</param>
    /// <returns>true if the number is a palindrome; otherwise, false.</returns>
    public static bool IsPalindrome(int x)
    {
        // Negative numbers are not palindromes (the minus sign breaks symmetry)
        if (x < 0)
            return false;

        string numberString = x.ToString();
        string reversed = new string(numberString.Reverse().ToArray());
        return numberString.Equals(reversed, StringComparison.Ordinal);
    }
}
