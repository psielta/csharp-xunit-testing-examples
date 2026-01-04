using FluentAssertions;
using TwoSumProj.Services;

namespace TwoSum.Tests;

public class TwoSumServiceTests
{
    private readonly TwoSumService _sut;

    public TwoSumServiceTests()
    {
        _sut = new TwoSumService();
    }

    [Fact]
    public void TwoSum_WithValidArrayAndTarget_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [2, 7, 11, 15];
        int target = 9;

        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo([0, 1]);
    }

    [Fact]
    public void TwoSum_WithNonConsecutiveIndices_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [3, 2, 4];
        int target = 6;

        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo([1, 2]);
    }

    [Fact]
    public void TwoSum_WithDuplicateNumbers_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [3, 3];
        int target = 6;

        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo([0, 1]);
    }

    [Theory]
    [InlineData(new int[] { 2, 7, 11, 15 }, 9, new int[] { 0, 1 })]
    [InlineData(new int[] { 3, 2, 4 }, 6, new int[] { 1, 2 })]
    [InlineData(new int[] { 3, 3 }, 6, new int[] { 0, 1 })]
    [InlineData(new int[] { 1, 2, 3, 4, 5 }, 9, new int[] { 3, 4 })]
    [InlineData(new int[] { -1, -2, -3, -4 }, -5, new int[] { 0, 3 })]
    public void TwoSum_WithVariousInputs_ReturnsExpectedIndices(
        int[] nums,
        int target,
        int[] expectedIndices)
    {
        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo(expectedIndices);
    }

    [Fact]
    public void TwoSum_WithNoSolution_ThrowsArgumentException()
    {
        // Arrange
        int[] nums = [1, 2, 3, 4];
        int target = 100;

        // Act
        Action act = () => _sut.TwoSum(nums, target);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*nao possui 02 itens*");
    }

    [Fact]
    public void TwoSum_WithEmptyArray_ThrowsArgumentException()
    {
        // Arrange
        int[] nums = [];
        int target = 5;

        // Act
        Action act = () => _sut.TwoSum(nums, target);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TwoSum_WithSingleElement_ThrowsArgumentException()
    {
        // Arrange
        int[] nums = [5];
        int target = 5;

        // Act
        Action act = () => _sut.TwoSum(nums, target);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TwoSum_WithNullArray_ThrowsArgumentNullException()
    {
        // Arrange
        int[]? nums = null;
        int target = 5;

        // Act
        Action act = () => _sut.TwoSum(nums!, target);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("nums");
    }

    [Fact]
    public void TwoSum_WithNegativeNumbers_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [-3, 4, 3, 90];
        int target = 0;

        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo([0, 2]);
    }

    [Fact]
    public void TwoSum_WithZeroTarget_ReturnsCorrectIndices()
    {
        // Arrange
        int[] nums = [0, 4, 3, 0];
        int target = 0;

        // Act
        int[] result = _sut.TwoSum(nums, target);

        // Assert
        result.Should().BeEquivalentTo([0, 3]);
    }
}
