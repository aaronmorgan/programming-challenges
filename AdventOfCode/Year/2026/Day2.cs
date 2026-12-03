using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day2
{
    [Theory]
    [InlineData("Day2DevelopmentTesting1.txt", 16)]
    [InlineData("Day2DevelopmentTesting2.txt", 11)]
    [InlineData("Day2DevelopmentTesting3.txt", 30)]
    [InlineData("Day2DevelopmentTesting4.txt", 35)]
    [InlineData("Day2.txt", 3960)]
    public void Day1_Part1_Fulminating_Farmland(string filename, int expectedAnswerPart1)
    {
        char[] waypointArray = ['r', 'o', 'y', 'g', 'b', 'v'];

        var program = InputParser.ReadAllText("2026/" + filename);

        int j;
        var r = GetWaypointDistance('r', program[0]);

        for (j = 0; j < program.Length - 1; j++)
        {
            var waypoint = program[j];

            var a = GetWaypointDistance(waypoint, program[j + 1]);

            r += a;
        }

        Assert.Equal(expectedAnswerPart1, r);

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
    }
}
