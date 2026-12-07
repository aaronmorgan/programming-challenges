using Common.Utilities;
using Xunit.Abstractions;

namespace AdventOfCode.Year._2026;

public class Day3
{
    private readonly ITestOutputHelper _out;

    public Day3(ITestOutputHelper output) => _out = output;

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
                for (var searchCol = col + 1; searchCol < colCount; searchCol++)
                {
                    if (input[row, searchCol] is not '#') continue;

                    var distance = searchCol - col;

                    (int r, int c)[] targets = [(row + distance, col), (row + distance, col + distance)];

                    if (targets.All(p => p is { r: >= 0, c: >= 0 } && p.r < rowCount && p.c < colCount && input[p.r, p.c] == '#'))
                    {
                        result++;
                    }
                }
            }
        }

        Assert.Equal(expectedAnswer, result);
    }

    [Theory]
    [InlineData("Day3DevelopmentTesting11.txt", 1)]
    [InlineData("Day3DevelopmentTesting12.txt", 1)]
    [InlineData("Day3DevelopmentTesting13.txt", 1)]
    [InlineData("Day3DevelopmentTesting14.txt", 1)]
    [InlineData("Day3DevelopmentTesting15.txt", 6)]
    [InlineData("Day3DevelopmentTesting16.txt", 6)]
    [InlineData("Day3DevelopmentTesting17.txt", 5)]
    [InlineData("Day3DevelopmentTesting18.txt", 196)]
    [InlineData("Day3DevelopmentTesting19.txt", 1)]
    [InlineData("Day3.txt", 1920)]
    public void Day3_Part2_Foggy_Forest(string filename, int expectedAnswer)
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

                int searchRow = row;

                // From this # look forward to the right looking for another #, if one is found determine the distance (D) and see
                // if there are matching trees D down from our position.
                for (var searchCol = col + 1; searchCol <= colCount; searchCol++)
                {
                    if (searchRow >= rowCount)
                    {
                        break;
                    }

                    if (searchCol >= colCount)
                    {
                        // Move to the next row and reset to the starting column.
                        searchRow++;
                        searchCol = col;
                        continue;
                    }

                    // Look to the right from our starting position, is there a tree?
                    if (input[searchRow, searchCol] is not '#')
                    {
                        continue;
                    }

                    var distance = searchCol - col;

                    // We already have top left, that's the co-ordinate that triggered this deeper search, top left is row/col
                    (int r, int c)[] targets =
                    [
                        (row, col), // Top left
                        (searchRow, searchCol), // Top right 
                        (row + distance, col - (searchRow - row)), // Bottom left
                        (searchRow + distance, searchCol - (searchRow - row)) // Bottom right  
                    ]; 

                    if (targets.All(p => p is { r: >= 0, c: >= 0 } && p.r < rowCount && p.c < colCount && input[p.r, p.c] == '#'))
                    {
                        //_out.WriteLine(string.Join(", ", targets));

                        result++;
                    }
                }
            }
        }

        Assert.Equal(expectedAnswer, result);
    }
}
