namespace Palindrome.Tests;

using FluentAssertions;
using Palindrome.Services;
using Xunit;

/// <summary>
/// Unit tests for the PalindromeService class.
/// </summary>
public class PalindromeServiceTests
{
    #region Required Test Cases

    [Theory]
    [InlineData(121, true)]    // Palindrome: reads same forwards and backwards
    [InlineData(-121, false)]  // Negative numbers are not palindromes
    [InlineData(10, false)]    // Not a palindrome: 10 != 01
    public void IsPalindrome_WithRequiredTestCases_ReturnsExpectedResult(int number, bool expected)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().Be(expected, because: $"{number} should {(expected ? "" : "not ")}be a palindrome");
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void IsPalindrome_WithZero_ReturnsTrue()
    {
        // Arrange
        int number = 0;

        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeTrue(because: "zero is a single digit and reads the same forwards and backwards");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(9)]
    public void IsPalindrome_WithSingleDigit_ReturnsTrue(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeTrue(because: "single digit numbers are always palindromes");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    [InlineData(-9)]
    public void IsPalindrome_WithNegativeSingleDigit_ReturnsFalse(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeFalse(because: "negative numbers have a minus sign which breaks symmetry");
    }

    #endregion

    #region Two Digit Numbers

    [Theory]
    [InlineData(11)]
    [InlineData(22)]
    [InlineData(33)]
    [InlineData(99)]
    public void IsPalindrome_WithTwoDigitPalindromes_ReturnsTrue(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(12)]
    [InlineData(23)]
    [InlineData(10)]
    public void IsPalindrome_WithTwoDigitNonPalindromes_ReturnsFalse(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region Large Numbers

    [Theory]
    [InlineData(12321)]
    [InlineData(123321)]
    [InlineData(1234321)]
    [InlineData(123454321)]
    public void IsPalindrome_WithLargeSymmetricNumbers_ReturnsTrue(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(12345)]
    [InlineData(123456)]
    [InlineData(1234567)]
    public void IsPalindrome_WithLargeNonSymmetricNumbers_ReturnsFalse(int number)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region Numbers with Zeros

    [Theory]
    [InlineData(100, false)]    // 100 != 001
    [InlineData(1000, false)]   // 1000 != 0001
    [InlineData(10001, true)]   // 10001 == 10001
    [InlineData(10101, true)]   // 10101 == 10101
    public void IsPalindrome_WithLeadingOrTrailingZeros_ReturnsExpectedResult(int number, bool expected)
    {
        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().Be(expected);
    }

    #endregion

    #region Boundary Values

    [Fact]
    public void IsPalindrome_WithIntMaxValue_ReturnsFalse()
    {
        // Arrange - int.MaxValue = 2147483647 (not a palindrome)
        int number = int.MaxValue;

        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsPalindrome_WithIntMinValue_ReturnsFalse()
    {
        // Arrange - int.MinValue is negative
        int number = int.MinValue;

        // Act
        bool result = PalindromeService.IsPalindrome(number);

        // Assert
        result.Should().BeFalse(because: "negative numbers are not palindromes");
    }

    #endregion
}
