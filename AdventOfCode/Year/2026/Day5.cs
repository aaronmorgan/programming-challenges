using Common.Utilities;

namespace AdventOfCode.Year._2026;

public class Day5
{
    [Theory]
    [InlineData("Day5DevelopmentTesting1.txt", 4268)]
    [InlineData("Day5.txt", 22118)]
    public void Day5_Part1_Rhythmic_Factory(string filename, int expectedAnswer)
    {
        var input = InputParser.ReadAllText($"2026/{filename}");
        var result = new HashSet<int> { 0 };

        List<string> buttons = [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim('[', ']'))];

        HashSet<string> buttonCombinations = [];

        // Create a hashset of all possible button combinations up to max 3 buttons
        RecursiveButtonAdder(buttonCombinations, 3);

        // Iterate over all the possible button combinations and calculate the new value
        foreach (var combination in buttonCombinations)
        {
            result.Add(ProcessButtonCombination(combination));
        }

        Assert.Equal(expectedAnswer, result.Select(x => x).Distinct().Sum());

        return;

        void RecursiveButtonAdder(HashSet<string> combinations, int maxDepth, string? prefix = null)
        {
            if (maxDepth is 0) return;

            foreach (var button in buttons)
            {
                var str = prefix is null ? button : $"{prefix},{button}";

                combinations.Add(str);

                RecursiveButtonAdder(combinations, maxDepth - 1, str);
            }
        }

        int ProcessButtonCombination(string buttonCombination)
        {
            var newValue = 0;

            foreach (var b in buttonCombination.Split(','))
            {
                newValue = PerformOperation(newValue, b);
            }

            return newValue;
        }

        int PerformOperation(int inputValue, string button)
        {
            if (button.StartsWith('*'))
            {
                return inputValue * int.Parse(button.TrimStart('*'));
            }

            if (button.StartsWith('/'))
            {
                if (inputValue is 0) return inputValue;

                return inputValue / int.Parse(button.TrimStart('/'));
            }

            if (button.Contains("->"))
            {
                var values = button.Split("->");

                return int.Parse(inputValue.ToString().Replace(values[0], values[1]));
            }

            if (button.Contains("oct"))
            {
                return int.Parse(Convert.ToString(inputValue, 8));
            }

            if (button.Contains("bksp"))
            {
                if (inputValue < 10) return 0;

                return int.Parse(inputValue.ToString()[^2].ToString());
            }

            if (inputValue is 0) return int.Parse(button);

            return int.Parse(inputValue + button);
        }
    }

    [Theory]
    [InlineData("Day5DevelopmentTesting1.txt", 3, 4268)]
    [InlineData("Day5DevelopmentTesting1.txt", 6, 35332647)]
    //[InlineData("Day5.txt", 22118)]
    public void Day5_Part22_Rhythmic_Factory(string filename, int depth, int expectedAnswer)
    {
        var input = InputParser.ReadAllText($"2026/{filename}");
        var result = new HashSet<int> { 0 };

        List<string> buttons = [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim('[', ']'))];

        HashSet<string> buttonCombinations = [];

        // Create a hashset of all possible button combinations up to max 3 buttons
        RecursiveButtonAdder(buttonCombinations, depth);

        // Iterate over all the possible button combinations and calculate the new value
        foreach (var combination in buttonCombinations)
        {
            result.Add(ProcessButtonCombination(combination));
        }

        Assert.Equal(expectedAnswer, result.Select(x => x).Distinct().Sum());

        return;

        void RecursiveButtonAdder(HashSet<string> combinations, int maxDepth, string? prefix = null)
        {
            if (maxDepth is 0) return;

            foreach (var button in buttons)
            {
                var str = prefix is null ? button : $"{prefix},{button}";

                combinations.Add(str);

                RecursiveButtonAdder(combinations, maxDepth - 1, str);
            }
        }

        int ProcessButtonCombination(string buttonCombination)
        {
            var newValue = 0;

            foreach (var b in buttonCombination.Split(','))
            {
                var tmpValue = PerformOperation(newValue, b);

                if (tmpValue.ToString().Length < 5)
                {
                    newValue = tmpValue;
                }
                else
                {
                    var a = 5;
                }
            }

            return newValue;
        }

        int PerformOperation(int inputValue, string button)
        {
            if (button.StartsWith('*'))
            {
                return inputValue * int.Parse(button.TrimStart('*'));
            }

            if (button.StartsWith('/'))
            {
                if (inputValue is 0) return inputValue;

                return inputValue / int.Parse(button.TrimStart('/'));
            }

            if (button.Contains("->"))
            {
                var values = button.Split("->");

                return int.Parse(inputValue.ToString().Replace(values[0], values[1]));
            }

            if (button.Contains("oct"))
            {
                return int.Parse(Convert.ToString(inputValue, 8));
            }

            if (button.Contains("bksp"))
            {
                if (inputValue < 10) return 0;

                return int.Parse(inputValue.ToString()[^2].ToString());
            }

            if (inputValue is 0) return int.Parse(button);

            return int.Parse(inputValue + button);
        }
    }


    [Theory]
    [InlineData("Day5DevelopmentTesting1.txt", 35332647)]
//    [InlineData("Day5.txt", 22118)]
    public void Day5_Part2_Rhythmic_Factory(string filename, int expectedAnswer)
    {
        var input = InputParser.ReadAllText($"2026/{filename}");
        var result = new HashSet<int> { 0 };

        List<string> buttons = [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim('[', ']'))];

        HashSet<string> buttonCombinations = [];

        // Create a hashset of all possible button combinations up to max 3 buttons
        foreach (var t in buttons)
        {
            buttonCombinations.Add(t);

            foreach (var x in buttons)
            {
                buttonCombinations.Add(t + "," + x);

                foreach (var y in buttons)
                {
                    buttonCombinations.Add(t + "," + x + "," + y);
                }
            }
        }

        // Iterate over all the possible button combinations and calculate the new value
        foreach (var combination in buttonCombinations)
        {
            result.Add(ProcessButtonCombination(combination));
        }

        Assert.Equal(expectedAnswer, result.Select(x => x).Distinct().Sum());

        return;

        int ProcessButtonCombination(string buttonCombination)
        {
            var newValue = 0;

            foreach (var b in buttonCombination.Split(','))
            {
                newValue = PerformOperation(newValue, b);
            }

            return newValue;
        }

        int PerformOperation(int inputValue, string button)
        {
            if (button.StartsWith('*'))
            {
                return inputValue * int.Parse(button.TrimStart('*'));
            }

            if (button.StartsWith('/'))
            {
                if (inputValue is 0) return inputValue;

                return inputValue / int.Parse(button.TrimStart('/'));
            }

            if (button.Contains("->"))
            {
                var values = button.Split("->");

                return int.Parse(inputValue.ToString().Replace(values[0], values[1]));
            }

            if (button.Contains("oct"))
            {
                return int.Parse(Convert.ToString(inputValue, 8));
            }

            if (button.Contains("bksp"))
            {
                if (inputValue < 10) return 0;

                return int.Parse(inputValue.ToString()[^2].ToString());
            }

            if (inputValue is 0) return int.Parse(button);

            return int.Parse(inputValue + button);
        }
    }
}
