using System.Collections.Generic;
using System.Linq;

namespace Advent._2026;

[AoC(2026)]
public class Day04() : Day(4, 2026)
{
    public override object Part1(List<string> input)
    {
        return input.Sum(MinimumInstructions);
    }

    public override object Part2(List<string> input)
    {
        return MinimumInstructions(string.Concat(input));
    }

    private static int MinimumInstructions(string barcode)
    {
        for (var length = 1; length <= barcode.Length; length++)
        {
            var colors = new char[length];
            var matches = true;
            for (var i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] == '?')
                    continue;

                var pos = i % length;
                if (colors[pos] != '\0' && colors[pos] != barcode[i])
                {
                    matches = false;
                    break;
                }

                colors[pos] = barcode[i];
            }

            if (matches)
                return length;
        }

        return barcode.Length;
    }
}

