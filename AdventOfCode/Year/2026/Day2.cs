using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day2
{
    [Theory]
    [InlineData("Day2DevelopmentTesting1.txt", 16, false)]
    [InlineData("Day2DevelopmentTesting2.txt", 11, false)]
    [InlineData("Day2DevelopmentTesting3.txt", 30, false)]
    [InlineData("Day2DevelopmentTesting4.txt", 35, false)]
    [InlineData("Day2DevelopmentTesting5.txt", 32, true)]
    [InlineData("Day2DevelopmentTesting6.txt", 55, true)]
    [InlineData("Day2DevelopmentTesting7.txt", 103, true)]
    [InlineData("Day2.txt", 3960, false)]
    [InlineData("Day2.txt", 6445, true)]
    public void Day2_Part1_and_Part2_Fulminating_Farmland(string filename, int expectedAnswerPart1, bool isPart2)
    {
        char[] waypointArray = ['r', 'o', 'y', 'g', 'b', 'v'];

        var program = InputParser.ReadAllText("2026/" + filename);

        if (isPart2)
        {
            program = SortProgram(program);
        }

        int j;
        var result = GetWaypointDistance('r', program[0]);

        for (j = 0; j < program.Length - 1; j++)
        {
            var waypoint = program[j];

            var a = GetWaypointDistance(waypoint, program[j + 1]);

            result += a;
        }

        Assert.Equal(expectedAnswerPart1, result);

        return;

        int GetWaypointDistance(char currentWaypoint, char nextWaypoint)
        {
            if (currentWaypoint == nextWaypoint) return 6; // It's the same char, full loop in the waypoint array.

            var startIndex = waypointArray.IndexOf(currentWaypoint);
            var endIndex = waypointArray.IndexOf(nextWaypoint);

            // The next waypoint is in a higher array position than the current waypoint.
            if (endIndex > startIndex)
            {
                return endIndex - startIndex;
            }

            // We've looped back around to earlier in the array.
            // Calculate the lenght of the array - the difference between the start and end positions.
            if (endIndex < startIndex)
            {
                return 6 - (startIndex - Math.Abs(endIndex));
            }

            return 0;
        }

        string SortProgram(string input)
        {
            var tmpInput = input
                .Replace("r", "6 ")
                .Replace("o", "1 ")
                .Replace("y", "2 ")
                .Replace("g", "3 ")
                .Replace("b", "4 ")
                .Replace("v", "5 ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return string.Concat(tmpInput.Order().Reverse())
                .Replace("6", "r")
                .Replace("1", "o")
                .Replace("2", "y")
                .Replace("3", "g")
                .Replace("4", "b")
                .Replace("5", "v");
        }
    }
}
