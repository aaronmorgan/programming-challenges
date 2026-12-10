using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day7
{
    private const int Year = 2026;

    [Theory]
    [InlineData("Day7DevelopmentTesting1.txt", 10185, 13797)]
    [InlineData("Day7.txt", 10473, 16877)]
    public void Day7_Part1_Lava_Flows(string filename, int expectedXPos, int expectedYPos)
    {
        Dictionary<string, string> instructions = [];

        foreach (var line in InputParser.ReadAllLines($"{Year}/{filename}"))
        {
            var index = line.IndexOf(' ');

            if (!instructions.TryAdd(line[..index], line[(index + 4)..]))
            {
                var existingInstruction = instructions[line[..index]];

                if (existingInstruction.Contains("from"))
                {
                    var from = existingInstruction.Split(' ')[^1];

                    if (!instructions.TryGetValue(from, out _))
                    {
                        instructions[from] = line[(index + 4)..];
                    }
                }
            }
        }

        var instruction = instructions["SHOVEL"];

        var result = GetChar(instruction);

        Assert.Equal((expectedXPos, expectedYPos), (result.x, result.y));

        return;

        // Main instruction decision handler 
        (int x, int y) GetChar(string str)
        {
            if (str.StartsWith("at"))
            {
                return GetAt(str);
            }
            
            if (str.Contains("from"))
            {
                return GetFrom(str);
            }

            if (str.Contains("between"))
            {
                return GetBetween(str);
            }

            throw new NotImplementedException();
        }

        // at 9960,13817
        (int x, int y) GetAt(string atString)
        {
            var a = atString.Split(' ');
            var b = a[^1].Split(',');
            return (int.Parse(b[^2]), int.Parse(b[^1]));
        }

        (int x, int y) GetLocationByName(string locationKey)
        {
            return GetChar(instructions[locationKey]);
        }

        // +17,-161 from A
        (int x, int y) GetFrom(string fromString)
        {
            var from = fromString.Split(' ');

            var location = GetLocationByName(from[^1]);

            var fromPoint = from[0].Split(',');

            var operation = fromPoint[0][0];
            if (operation == '+')
            {
                location.x += int.Parse(fromPoint[0][1..]);
            }

            if (operation == '-')
            {
                location.x -= int.Parse(fromPoint[0][1..]);
            }

            operation = fromPoint[1][0];
            if (operation == '+')
            {
                location.y += int.Parse(fromPoint[1][1..]);
            }

            if (operation == '-')
            {
                location.y -= int.Parse(fromPoint[1][1..]);
            }

            return (location.x, location.y);
        }

        // between F and C
        (int x, int y) GetBetween(string z)
        {
            var l = z.Split(' ');

            var pointA = GetLocationByName(l[^1]);
            var pointB = GetLocationByName(l[^3]);

            if (pointB.x > pointA.x)
            {
                (pointA.x, pointB.x) = (pointB.x, pointA.x);
            }

            if (pointB.y > pointA.y)
            {
                (pointA.y, pointB.y) = (pointB.y, pointA.y);
            }

            var differenceX = pointA.x - pointB.x;
            var differenceY = pointA.y - pointB.y;

            return (pointB.x + differenceX / 2, pointB.y + differenceY / 2);
        }
    }
}
