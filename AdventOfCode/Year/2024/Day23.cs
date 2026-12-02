using Common.Utilities;

namespace AdventOfCode.Year._2024;

public class Day23
{
    [Theory]
    [InlineData("Day23DevelopmentTesting1.txt", 7)]
    //  [InlineData("Day23.txt", 0)]
    public void Day23_LAN_Party(string filename, int expectedResult)
    {
        List<(string c1, string c2)> input = [];

        input.AddRange(InputParser
            .ReadAllLines("2024/" + filename)
            .Select(line => line.Split("-"))
            .Select(x => (x[0], x[1])));

        Dictionary<string, List<string>> computers = [];

        // Create a lookup table for each computer and it's connected computers.
        foreach (var t in input)
        {
            List<string>? w = computers.TryGetValue(t.c1, out var c1) ? c1 : null;

            if (w == null)
            {
                computers.Add(t.c1, [t.c2]);
            }
            else
            {
                w.Add(t.c2);
                computers[t.c1] = w;
            }

            List<string>? x = computers.TryGetValue(t.c2, out var c2) ? c2 : null;

            if (x == null)
            {
                computers.Add(t.c2, [t.c1]);
            }
            else
            {
                x.Add(t.c1);
                computers[t.c2] = x;
            }
        }

        List<(string c1, string c2, string c3)> multiplayerConnections = [];

        foreach (KeyValuePair<string, List<string>> t in computers)
        {
            foreach (string v in t.Value)
            {
                foreach (string c in computers[v])
                {
                    if (c == t.Key) continue;
                    
                    foreach (var w in computers[c])
                    {
                        if (w == v) continue;
                        
                        if (computers[w].Contains(t.Key))
                        {
                            multiplayerConnections.Add((t.Key, w, c));
                        }
                    }
                }
            }
        }

        // Filter for multiplayer connections that don't include a computer that starts with T.
        List<(string c1, string c2, string c3)> resultSet = [];

        resultSet.AddRange(multiplayerConnections
            .Where(x => x.c1.StartsWith('t') ||
                        x.c2.StartsWith('t') ||
                        x.c3.StartsWith('t')));

        Assert.Equal(expectedResult, resultSet.Count);
    }
}