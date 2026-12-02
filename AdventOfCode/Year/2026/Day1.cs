using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day1
{
    [Theory]
    [InlineData("Day1DevelopmentTesting1.txt", 186276, 193050)]
    [InlineData("Day1.txt", 59343240, 305154080)]
    public void Day1_Part1_Dusty_Shed(string filename, int expectedAnswerPart1, int expectedAnswerPart2)
    {
        var idCounts = new Dictionary<int, int>();

        foreach (var line in InputParser.ReadAllLines("2026/" + filename))
        {
            var i = int.Parse(line);

            if (!idCounts.TryAdd(i, 1))
            {
                idCounts[i]++;
            }
        }

        var sortedIds = idCounts.OrderByDescending(x => x.Value).ToList();

        var result = sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;

        Assert.Equal(expectedAnswerPart1, result);
        
        sortedIds = [.. idCounts.OrderBy(x => x.Value)];
        
        result = sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;
        Assert.Equal(expectedAnswerPart2, result);
    }
}
