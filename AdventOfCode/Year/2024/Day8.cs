using Common.Types;
using Common.Utilities;

namespace AdventOfCode.Year._2024;

public class Day8
{
    [Theory]
    // [InlineData("Day8DevelopmentTesting1.txt", 14, Part.One)]
    // [InlineData("Day8DevelopmentTesting2.txt", 2, Part.One)]
    // [InlineData("Day8DevelopmentTesting3.txt", 4, Part.One)]
    [InlineData("Day8DevelopmentTesting1.txt", 34, Part.Two)]
    [InlineData("Day8DevelopmentTesting4.txt", 9, Part.Two)]
    //  [InlineData("Day8.txt", 285, Part.One)]
    public void Day8_Resonant_Collinearity(string filename, int expectedAnswer, Part part)
    {
        char[,] input = InputParser.ReadAllChars("2024/" + filename);

        List<(char frequency, Point point)> antennaLocations = [];

        // Locate all antenna locations.
        for (int row = 0; row < input.GetLength(0); row++)
        {
            for (int column = 0; column < input.GetLength(1); column++)
            {
                if (input[row, column] != '.')
                {
                    antennaLocations.Add((input[row, column], new Point(column, row)));
                }
            }
        }

        var antennaGroups = antennaLocations.GroupBy(x => x.frequency).OrderBy(x => x.Key).ToArray();

        if (part == Part.One) Assert.Equal(expectedAnswer, Part1AntinodeLocationResolver());
        if (part == Part.Two) Assert.Equal(expectedAnswer, Part2AntinodeLocationResolver());

        return;

        bool IsOutOfBounds(Point p) =>
            p.X < 0 || p.X > input.GetLength(1) - 1 || p.Y < 0 || p.Y > input.GetLength(0) - 1;

        int Part1AntinodeLocationResolver()
        {
            HashSet<Point> antinodes = [];

            // Plot all viable antinode locations.
            foreach (var antennaGroup in antennaGroups)
            {
                foreach (var a in antennaGroup)
                {
                    foreach (var b in antennaGroup)
                    {
                        // Don't process the parent antenna from the outer loop.
                        if (b.point == a.point) continue;

                        int y, x;

                        // Locate the relative offset position of the Point.
                        if (a.point.Y < b.point.Y)
                        {
                            y = a.point.Y - Math.Abs(a.point.Y - b.point.Y);
                        }
                        else
                        {
                            y = a.point.Y + Math.Abs(a.point.Y - b.point.Y);
                        }

                        if (a.point.X < b.point.X)
                        {
                            x = a.point.X - Math.Abs(a.point.X - b.point.X);
                        }
                        else
                        {
                            x = a.point.X + Math.Abs(a.point.X - b.point.X);
                        }

                        var point = new Point(x, y);

                        if (!IsOutOfBounds(point)) antinodes.Add(point);
                    }
                }
            }

            return antinodes.Count;
        }

        int Part2AntinodeLocationResolver()
        {
            HashSet<Point> antinodes = [];

            // Plot all viable antinode locations.
            foreach (var antennaGroup in antennaGroups)
            {
                foreach (var a in antennaGroup)
                {
                    foreach (var b in antennaGroup)
                    {
                        // Don't process the parent antenna from the outer loop.
                        if (b.point == a.point) continue;

                        int x = Math.Abs(a.point.X - b.point.X);
                        int y = Math.Abs(a.point.Y - b.point.Y);

                        var pointA = new Point(a.point.Y - y, a.point.X - x);

                        // Locate the relative offset position of the Point.
                        while (true)
                        {
                            var outofBoundsA = IsOutOfBounds(pointA);
                            if (outofBoundsA) break;

                            antinodes.Add(pointA);

                            pointA = new Point(pointA.Y - y, pointA.X - x);
                        }

                        x = Math.Abs(a.point.X - b.point.X);
                        y = Math.Abs(a.point.Y - b.point.Y);

                        var pointB = new Point(b.point.Y + y, b.point.X + x);

                        while (true)
                        {
                            var outofBoundsB = IsOutOfBounds(pointB);
                            if (outofBoundsB) break;

                            antinodes.Add(pointB);


                            pointB = new Point(pointB.Y + y, pointB.X + x);
                        }
                    }
                }
            }

            return antinodes.Count;
        }
    }
}