using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day3
{
    private const int Year = 2026;

    [Theory]
    [InlineData("Day3DevelopmentTesting1.txt", 1)]
    [InlineData("Day3DevelopmentTesting2.txt", 1)]
    [InlineData("Day3DevelopmentTesting3.txt", 1)]
    [InlineData("Day3DevelopmentTesting4.txt", 1)]
    [InlineData("Day3DevelopmentTesting5.txt", 2)]
    [InlineData("Day3DevelopmentTesting6.txt", 2)]
    [InlineData("Day3DevelopmentTesting7.txt", 2)]
    [InlineData("Day3DevelopmentTesting8.txt", 2)]
    [InlineData("Day3DevelopmentTesting9.txt", 5)]
    [InlineData("Day3DevelopmentTesting10.txt", 30)]
    [InlineData("Day3.txt", 374)]
    public void Day3_Part1_Foggy_Forest(string filename, int expectedAnswer)
    {
        var input = InputParser.ReadAllChars($"{Year}/{filename}");
        var result = 0;
        var rowCount = input.GetLength(0);
        var colCount = input.GetLength(1);

        for (var row = 0; row < rowCount; row++)
        {
            for (var col = 0; col < colCount; col++)
            {
                if (input[row, col] is not '#') continue;

                // From this # look forward to the right looking for another #, if one is found determine the distance (D) and see
                // if there are matching trees D down from our position.
                for (var i = col + 1; i < colCount; i++)
                {
                    if (input[row, i] is not '#') continue;

                    var distance = i - col;

                    if (row + distance < rowCount && col + distance < colCount &&
                        input[row + distance, col] is '#' && input[row + distance, col + distance] is '#')
                    {
                        result++;
                    }
                }
            }
        }

        Assert.Equal(expectedAnswer, result);
    }
}
