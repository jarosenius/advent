using System.Collections.Generic;
using Advent.Common;

namespace Advent.y2026;

[AoC(2026)]
public class Day03() : Day(3, 2026)
{
    public override object Part1(List<string> input)
    {
        var count = 0L;

        for (var y = 0; y < input.Count - 1; y++)
        {
            var top = input[y];
            for (var x = 0; x < top.Length - 1; x++)
            {
                if (top[x] != '#')
                    continue;

                for (var side = 1; y + side < input.Count && x + side < top.Length; side++)
                {
                    if (top[x + side] != '#')
                        continue;

                    var bottom = input[y + side];
                    if (x + side < bottom.Length && bottom[x] == '#' && bottom[x + side] == '#')
                        count++;
                }
            }
        }

        return count;
    }
    public override object Part2(List<string> input)
    {
        return null;
    }
}

