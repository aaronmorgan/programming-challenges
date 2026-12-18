using System.Runtime.InteropServices;
using Xunit.Abstractions;

namespace AdventOfCode.Extensions;

public static class TestOutputHelperExtensions
{
    public static void Dump2DArray(this ITestOutputHelper outputHelper, char[,] input)
    {
        for (var row = 0; row < input.GetLength(0); row++)
        {
            // Create a zero-allocation view starting at [r, startCol] for colCount characters
            ReadOnlySpan<char> rowSlice = MemoryMarshal.CreateReadOnlySpan(ref input[row, 0], input.GetLength(1));
            outputHelper.WriteLine(rowSlice.ToString());
        }
        
        outputHelper.WriteLine(string.Empty);
    } 
}