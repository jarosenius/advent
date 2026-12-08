using System;
using System.Collections.Generic;
using System.Linq;

namespace Advent._2026;

[AoC(2026)]
public class Day02() : Day(2, 2026)
{
    private const string Colors = "roygbv";

    public override object Part1(List<string> input) => Solve(input, false);

    public override object Part2(List<string> input) => Solve(input, true);

    private static int Solve(List<string> input, bool rearrange)
    {
        var program = input.Single();
        var counts = new int[Colors.Length];
        var pos = 0;
        var dist = 0;
        foreach (var next in program.Select(ColorIndex))
        {
            if (rearrange)
                counts[next]++;
            else
            {
                dist += Distance(pos, next);
                pos = next;
            }
        }

        if (!rearrange)
            return dist;


        for (var offset = 0; offset < Colors.Length; offset++)
        {
            var next = offset == 0 ? 0 : Colors.Length - offset;
            var count = counts[next];
            if (count == 0)
                continue;

            dist += Distance(pos, next) + (count - 1) * Colors.Length;
            pos = next;
        }

        return dist;
    }

    private static int Distance(int from, int to)
    {
        var dist = to - from;
        return dist <= 0 ? dist + Colors.Length : dist;
    }

    private static int ColorIndex(char instruction)
    {
        var index = Colors.IndexOf(instruction);
        return index < 0 ? throw new ArgumentException($"Invalid waypoint color: {instruction}", nameof(instruction)) : index;
    }
}

