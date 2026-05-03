using CheckerBoardPositionNew;
using Xunit;

namespace CheckerBoardPositionNew.Tests;

public class CheckerBoardPositionTests
{

    [Theory]
    [InlineData(1, 1, 'A', "A1")]
    [InlineData(8, 8, 'H', "H8")]
    [InlineData(4, 5, 'D', "D5")]
    public void Constructor_ValidCoordinates_ShouldSetProperties(byte x, byte y, char expectedLetter, string expectedString)
    {
        // Act
        var position = new CheckerBoardPosition(x, y);

        // Assert
        Assert.Equal(x, position.X);
        Assert.Equal(y, position.Y);
        Assert.Equal(expectedLetter, position.XLetter);
        Assert.Equal(expectedString, position.ToString());
    }
    
    [Theory]
    [InlineData(0, 1)]
    [InlineData(9, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 9)]
    public void Constructor_InvalidCoordinates_ShouldThrowException(byte x, byte y)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(x, y));
    }


    [Theory]
    [InlineData("A1", 1, 1)]
    [InlineData("H8", 8, 8)]
    [InlineData("D4", 4, 4)]
    public void TryParse_ValidString_ShouldReturnTrueAndResult(string input, byte expectedX, byte expectedY)
    {
        // Act
        bool success = CheckerBoardPosition.TryParse(input, null, out var result);

        // Assert
        Assert.True(success);
        Assert.NotNull(result);
        Assert.Equal(expectedX, result.X);
        Assert.Equal(expectedY, result.Y);
    }

   
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A")]    // слишком коротко
    [InlineData("A11")]  // слишком длинно
    [InlineData("I1")]   // буква за пределами A-H
    [InlineData("A9")]   // цифра за пределами 1-8
    [InlineData("1A")]   // перепутан порядок
    public void TryParse_InvalidString_ShouldReturnFalse(string? input)
    {
        // Act
        bool success = CheckerBoardPosition.TryParse(input, null, out var result);

        // Assert
        Assert.False(success);
        Assert.Null(result);
    }
    
    
    [Fact]
    public void Parse_ValidString_ShouldReturnPosition()
    {
        // Act
        var result = CheckerBoardPosition.Parse("C3", null);

        // Assert
        Assert.Equal(3, result.X);
        Assert.Equal(3, result.Y);
    }
    
    
    [Fact]
    public void Parse_InvalidString_ShouldThrowFormatException()
    {
        // Act & Assert
        Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse("Z9", null));
    }
}