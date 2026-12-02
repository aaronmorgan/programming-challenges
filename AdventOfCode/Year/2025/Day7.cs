using Common.Utilities;

namespace AdventOfCode.Year._2025;

public class Day7
{
    [Theory]
    [InlineData("Day7DevelopmentTesting1.txt", 21, 40)]
    [InlineData("Day7.txt", 1658, 53916299384254)]
    public void Day7_Part1_and_Part2_Laboratories(string filename, long part1ExpectedAnswer, long part2ExpectedAnswer)
    {
        char[,] input = InputParser.ReadAllChars($"2025/{filename}");
        long result = 0;

        var startColumn = 0;
        for (var col = 0; col < input.GetLength(1); col++)
        {
            if (input[0, col] != 'S') continue;

            startColumn = col;
            input[1, col] = '|';

            break;
        }

        input[1, startColumn] = '|';

        for (var row = 1; row < input.GetLength(0); row++)
        {
            for (var col = 0; col < input.GetLength(1); col++)
            {
                if (input[row - 1, col] == '|')
                {
                    if (input[row, col] == '.')
                    {
                        // Continue the beam down.
                        input[row, col] = '|';
                    }
                    else if (input[row, col] == '^') // We've hit a splitter, ^
                    {
                        if (col > 0)
                        {
                            input[row, col - 1] = '|';
                        }

                        if (col < input.GetLength(1) - 1)
                        {
                            input[row, col + 1] = '|';
                        }

                        result++;
                    }
                }
            }
        }

        Dictionary<(int, int), long> seen = [];

        Assert.Equal(part1ExpectedAnswer, result);
        Assert.Equal(part2ExpectedAnswer, Score(0, startColumn));

        return;

        // Use memoization to store seen grid locations and the branching result.
        long Score(int ro, int co)
        {
            if (seen.ContainsKey((ro, co))) return seen[(ro, co)];

            long r;

            if (ro + 1 == input.GetLength(0))
            {
                r = 1;
            } else if (input[ro, co] == '^')
            {
                r = Score(ro + 1, co - 1) + Score(ro + 1, co + 1);
            }
            else
            {
                r = Score(ro + 1, co);
            }

            seen.Add((ro, co), r);

            return r;
        }
    }
}
