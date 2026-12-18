using AdventOfCode.Extensions;
using Common.Utilities;
using Xunit.Abstractions;

namespace AdventOfCode.Year._2026;

public class Day9(ITestOutputHelper outputHelper) : TestBase(outputHelper)
{
    [Theory]
    [InlineData("Day9DevelopmentTesting1.txt", 290521)]
    //  [InlineData("Day9DevelopmentTesting1a.txt", 290521)]
    //  [InlineData("Day9DevelopmentTesting2.txt", 50104)]
      [InlineData("Day9DevelopmentTesting3.txt", 1853455)]
    //[InlineData("Day9.txt", 0)]
    public void Day9_Part1_Peaceful_Parlor(string filename, long expectedAnswer)
    {
        var left = (0, -1);
        var right = (0, 1);
        var up = (0 - 1, 0);
        var down = (1, 0);

        var input = InputParser.ReadAllChars($"2026/{filename}");

        var rowCount = input.GetLength(0);
        var colCount = input.GetLength(1);

        ProcessCorners();

        for (var row = 0; row < rowCount; row++)
        {
            for (var col = 0; col < colCount; col++)
            {
                char currentChar = input[row, col]; // e.g. F

                //   if (currentChar is '.') continue;

                var connections = GetTraceConnections(row, col);

                if (currentChar is '.') // && connections.count is 2)
                {
                    var l = LookInDirection(left, row, col, range: 1);
                    var r = LookInDirection(right, row, col, range: 1);
                    var u = LookInDirection(up, row, col, range: 1);
                    var d = LookInDirection(down, row, col, range: 1);
                    
                    // Check for cells touching a boundary
                    if (l.c is '!' && u.c is '!')
                    {
                        input[row, col] = 'F';
                        continue;
                    }

                    if (l.c is '!' && d.c is '!')
                    {
                        input[row, col] = 'L';
                        continue;
                    }

                    if (r.c is '!' && u.c is '!')
                    {
                        input[row, col] = '7';
                        continue;
                    }

                    if (r.c is '!' && d.c is '!')
                    {
                        input[row, col] = 'J';
                        continue;
                    }
                     
                    // Check for cells touching other traces
                    if (u.c is 'F' && d.c is not '.' && d.c is not 'L')
                    {
                        CheckConnectionCount(u, d, row, col, 'L');
                        continue;
                    }

                    if (u.c is '7' && d.c is not '.' && d.c is not 'J')
                    {
                        CheckConnectionCount(u, d, row, col, 'J');
                        continue;
                    }
                    
                    if (d.c is 'L' && l.c is not '.' && l.c is not 'F')
                    {
                        CheckConnectionCount(u, d, row, col, 'F');
                        continue;
                    }
                    
                    if (d.c is '|' && l.c is 'F')
                    {
                        CheckConnectionCount(u, d, row, col, '7');
                        continue;
                    }
                    
                    if (d.c is '|' && r.c is '7')
                    {
                        CheckConnectionCount(u, d, row, col, 'F');
                        continue;
                    }
                    
                    if (d.c is 'J' && r.c is not '.' && r.c is not '7')
                    {
                        CheckConnectionCount(u, d, row, col, '7');
                        continue;
                    }

                    if (l.c is 'F' && r.c is not '.' && r.c is not '7')
                    {
                        CheckConnectionCount(l, r, row, col, '7');
                        continue;
                    }

                    if (l.c is 'L' && r.c is not '.' && r.c is not 'J')
                    {
                        CheckConnectionCount(l, r, row, col, 'J');
                        continue;
                    }

                    if (l.c is not '.' && l.c is not 'F' && u.c is not '.')
                    {
                        CheckConnectionCount(l,u, row, col, 'F');
                        continue;
                    }
                    
                    if (l.c is not '.' && l.c is not 'L' && d.c is not '.')
                    {
                        CheckConnectionCount(l, d, row, col, 'L');
                        continue;
                    }
                    
                    if (r.c is not '.' && r.c is not '7' && u.c is not '.')
                    {
                        CheckConnectionCount(r, u, row, col, '7');
                        continue;
                    }
                    
                    if (r.c is not '.' && r.c is not 'J' && d.c is not '.')
                    {
                        CheckConnectionCount(r, d, row, col, 'J');
                        continue;
                    }
                    
                }

   
            }
        }

        // Go back over the grid and complete any connecting traces
        for (var row = 0;
             row < rowCount;
             row++)
        {
            for (var col = 0; col < colCount; col++)
            {
                char currentChar = input[row, col]; // e.g. F

                if (currentChar is not '.') continue;

                if (row - 1 >= 0 && row < rowCount - 1)
                {
                    var upChar = input[row - 1, col];
                    var downChar = input[row + 1, col];

                    if (upChar is 'F' && downChar is 'L') input[row, col] = '|';
                    if (upChar is '7' && downChar is 'J') input[row, col] = '|';
                }

                if (col > 0 && col < colCount - 1)
                {
                    var rightChar = input[row, col + 1];
                    var leftChar = input[row, col - 1];


                    if (rightChar is '7' && leftChar is 'F') input[row, col] = '-';
                    if (rightChar is 'J' && leftChar is 'L') input[row, col] = '-';
                }
            }
        }

        OutputHelper.Dump2DArray(input);

        Assert.Equal(expectedAnswer, CalculateAnswer(input));
        return;

        void Up(char ch, (char c, int row, int col, int distance) cell, int currentRow, int currentCol)
        {
            if (cell.c != '!')
            {
                if (cell.c != ch)
                {
                    var x = GetTraceConnections(cell.row, cell.col);

                    if (x.count < 2)
                    {
                        input[cell.row + 1, cell.col] = ch;

                        if (currentRow - cell.row + 1 is 2) input[currentRow - 1, currentCol] = '-';
                    }
                }
            }
        }

        // Check connections for the traget cell to ensure there's not already 2 connections
        void CheckConnectionCount(
            (char c, int row, int col, int distance) a,
            (char c, int row, int col, int distance) b,
            int row,
            int col,
            char c)
        {
            if (GetTraceConnections(row, col).count == 2 &&
                GetTraceConnections(a.row, a.col).count < 2 &&
                GetTraceConnections(b.row, b.col).count < 2)
            {
                input[row, col] = c;
            }
        }

        (int count, List<(int, int)> connections) GetTraceConnections(int row, int col)
        {
            var result = (0, new List<(int, int)>());

          //  foreach (var (dr, dc) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (-1, 1), (1, 1), (1, -1) })
            foreach (var (dr, dc) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                // Bounds check
                if (row + dr < 0 || row + dr >= rowCount)
                {
                    continue;
                }

                if (col + dc < 0 || col + dc >= colCount)
                {
                    continue;
                }


                if (input[row + dr, col + dc] == '.') continue;

                result.Item1++;
                result.Item2.Add((row + dr, col + dc));
            }

            return result;
        }

        (char c, int row, int col, int distance) LookInDirection((int row, int col) direction, int row, int col, int range = -1, int distance = 0)
        {
            // If the caller passes a value > 0 then it'll decrement on each recursive call until zero when we exit.
            if (range == 0) return ('.', row, col, distance);

            int dr = row + direction.row;
            int dc = col + direction.col;

            while (true)
            {
                // Bounds check
                if (dr < 0 || dr >= rowCount)
                {
                    return ('!', dr, dc, distance);
                }

                if (dc < 0 || dc >= colCount)
                {
                    return ('!', dr, dc, distance);
                }

                char cell = input[dr, dc];

                if (cell is '.')
                {
                    // Look further in the direction we're pointing
                    return LookInDirection(direction, dr, dc, range - 1, distance + 1);
                }

                if (cell is '#') cell = '!';

                return (cell, dr, dc, distance);
            }
        }

        // One off function to set the corner elements
        void ProcessCorners()
        {
            if (input[0, 0] is '.') input[0, 0] = 'F';
            if (input[0, colCount - 1] is '.') input[0, colCount - 1] = '7';
            if (input[rowCount - 1, 0] is '.') input[rowCount - 1, 0] = 'L';
            if (input[rowCount - 1, colCount - 1] is '.') input[rowCount - 1, colCount - 1] = 'J';
        }

        // After completing the traces we need to calculate the time to print them.
        long CalculateAnswer(char[,] array)
        {
            var costs = new Dictionary<char, int> { { '|', 2 }, { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 } };

            long cost = 0;

            for (var row = 0; row < array.GetLength(0); row++)
            {
                for (var col = 0; col < array.GetLength(1); col++)
                {
                    var c = array[row, col];
                    if (c is '.' or '#') continue;

                    var baseCost = costs[c];
                    cost += baseCost * (1 + row + 1000 * col);
                }
            }

            return cost;
        }
    }
}
