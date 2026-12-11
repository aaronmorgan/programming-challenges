using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day11
{
    private const int Year = 2026;

    [Theory]
    [InlineData("Day11DevelopmentTesting1.txt", 2026, 3545)]
    [InlineData("Day11.txt", 2026, 0)]
    public void Day11_Part1_Sprawling_Warehouse(string filename, int startValue, int expectedAnswer)
    {
        long result = startValue;

        foreach (var line in InputParser.ReadAllLines($"{Year}/{filename}"))
        {
            var instructionElements = line.Split(' ');

            if (line.Contains("if"))
            {
                var conditionalOperand = instructionElements[^2];
                var value = long.Parse(instructionElements[^1]);

                switch (conditionalOperand)
                {
                    case ">" when result <= value:
                    case "<" when result >= value:
                        continue;
                }

                // We haven't failed the condition, continue to process the calculation                
            }

            var operand = instructionElements[3];

            if (instructionElements[2] is "acc")
            {
                switch (operand)
                {
                    case "+":
                    {
                        result += long.Parse(instructionElements[4]);
                        break;
                    }
                    
                    throw new NotImplementedException($"Unsupported operand '{operand}'");
                }
            } else {
                result = long.Parse(instructionElements[2]) - result;
            }
        }

        Assert.Equal(expectedAnswer, result);
    }
}
