using System.Collections.Generic;
using System.Linq;

namespace Advent.y2026;

[AoC(2026)]
public class Day01() : Day(1, 2026)
{
    public override object Part1(List<string> input) => Solve(input, true);

    public override object Part2(List<string> input) => Solve(input, false);

    private static int Solve(List<string> input, bool mostCommon)
    {
        var containers = input.ReadLinesAsInt().GroupBy(x => x);
        var ordered = mostCommon ? containers.OrderByDescending(g => g.Count()) : containers.OrderBy(g => g.Count());
        return ordered.Take(3).Aggregate(1, (product, g) => product * g.Key);
    }
}

