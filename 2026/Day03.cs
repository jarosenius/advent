using System.Collections.Generic;

namespace Advent.y2026;

[AoC(2026)]
public class Day03() : Day(3, 2026)
{
    public override object Part1(List<string> input) => Solve(input, false);

    public override object Part2(List<string> input) => Solve(input, true);

    private static long Solve(List<string> input, bool rotated)
    {
        var trees = new List<(int X, int Y)>();
        for (var y = 0; y < input.Count; y++)
        {
            for (var x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                    trees.Add((x, y));
            }
        }

        var count = 0L;
        for (var i = 0; i < trees.Count - 1; i++)
        {
            var first = trees[i];
            for (var j = i + 1; j < trees.Count; j++)
            {
                var second = trees[j];
                if (!rotated && first.Y != second.Y)
                    continue;

                var dx = second.X - first.X;
                var dy = second.Y - first.Y;

                CountOrientation(-dy, dx);
                CountOrientation(dy, -dx);
                continue;

                void CountOrientation(int pX, int pY)
                {
                    var third = (X: second.X + pX, Y: second.Y + pY);
                    var fourth = (X: first.X + pX, Y: first.Y + pY);
                    if (!IsTree(input, third.X, third.Y) || !IsTree(input, fourth.X, fourth.Y))
                        return;

                    if (IsBefore(first, third) && IsBefore(first, fourth) && IsBefore(second, fourth))
                        count++;
                }
            }
        }

        return count;
    }

    private static bool IsTree(List<string> input, int x, int y) =>
        y >= 0 && y < input.Count && x >= 0 && x < input[y].Length && input[y][x] == '#';

    private static bool IsBefore((int X, int Y) first, (int X, int Y) second) =>
        first.Y < second.Y || first.Y == second.Y && first.X < second.X;
}

