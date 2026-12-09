using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day8
{
    private const int Year = 2026;

    [Theory]
    [InlineData("Day8DevelopmentTesting1.txt", 60, 8, "dceacbed")]
    [InlineData("Day8.txt", 1457, 16, "kpsjpdjmkpdqvmkp")]
    public void Day3_Part1_Foggy_Forest(string filename, int passwordStart, int passwordLength, string expectedAnswer)
    {
        var input = InputParser.ReadAllText($"{Year}/{filename}");

        var tmpSeed = input;
        var index = 0;

        for (var i = 1; tmpSeed.Length < passwordStart + passwordLength; i++)
        {
            tmpSeed += new String(tmpSeed.Substring(index, i).Reverse().ToArray());
            index++;
        }

        var result = tmpSeed.Substring(passwordStart - 1, passwordLength);
        Assert.Equal(expectedAnswer, result);
    }
}
