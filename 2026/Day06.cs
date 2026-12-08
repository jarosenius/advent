using System;
using System.Collections.Generic;
using System.Linq;

namespace Advent.y2026;

[AoC(2026)]
public class Day06() : Day(6, 2026)
{
    public override object Part1(List<string> input)
    {
        var connections = ParseConnections(input);
        var dist = Distances(connections, Corners(connections));
        var maxDist = dist.Values.Max();
        return dist.Single(pair => pair.Value == maxDist).Key;
    }

    public override object Part2(List<string> input)
    {
        var connections = ParseConnections(input);
        var (x, y) = UsedExampleData
            ? FindCoordinates(connections, 7, (1, 11, 20), (2, 10, 22), (3, 12, 20))
            : FindCoordinates(connections, 2026, (1, 47, 30), (2, 29, 59), (3, 56, 35));
        return $"{x},{y}";
    }

    private static (int X, int Y) FindCoordinates(
        Dictionary<int, HashSet<int>> connections, int target,
        (int Id, int X, int Y) first, (int Id, int X, int Y) second, (int Id, int X, int Y) third)
    {
        var corners = Corners(connections);
        var fromFirst = Distances(connections, [corners[0]]);
        var adjacent = corners.Skip(1).MinBy(corner => fromFirst[corner]);
        var side = fromFirst[adjacent];
        var fromSecond = Distances(connections, [adjacent]);

        var firstPos = Position(first.Id);
        var secondPos = Position(second.Id);
        var thirdPos = Position(third.Id);
        var targetPos = Position(target);

        for (var swap = 0; swap < 2; swap++)
        {
            foreach (var x in new[] { -1, 1 })
            {
                foreach (var y in new[] { -1, 1 })
                {
                    var (startX, startY) = Transform(firstPos);
                    var (offsetX, offsetY) = (first.X - startX, first.Y - startY);
                    var (secondX, secondY) = Transform(secondPos);
                    var (thirdX, thirdY) = Transform(thirdPos);
                    if (secondX + offsetX != second.X ||
                        secondY + offsetY != second.Y ||
                        thirdX + offsetX != third.X ||
                        thirdY + offsetY != third.Y)
                        continue;

                    var (resultX, resultY) = Transform(targetPos);
                    return (resultX + offsetX, resultY + offsetY);

                    (int X, int Y) Transform((int X, int Y) position) =>
                        swap == 0
                            ? (x * position.X, y * position.Y)
                            : (x * position.Y, y * position.X);
                }
            }
        }

        throw new InvalidOperationException("The lights don't match the grid.");

        (int X, int Y) Position(int light)
        {
            var a = fromFirst[light];
            var b = fromSecond[light];
            return ((a - b + side) / 2, (a + b - side) / 2);
        }
    }

    private static Dictionary<int, HashSet<int>> ParseConnections(List<string> input)
    {
        var connections = new Dictionary<int, HashSet<int>>();
        foreach (var line in input)
        {
            var parts = line.Split('-');
            var light = int.Parse(parts[0]);
            foreach (var neighbor in parts[1].Split(',').Select(int.Parse))
            {
                if (!connections.ContainsKey(light))
                    connections[light] = [];
                if (!connections.ContainsKey(neighbor))
                    connections[neighbor] = [];
                connections[light].Add(neighbor);
                connections[neighbor].Add(light);
            }
        }

        return connections;
    }

    private static int[] Corners(Dictionary<int, HashSet<int>> connections) =>
        [.. connections.Where(pair => pair.Value.Count == 2).Select(pair => pair.Key)];

    private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> connections, IEnumerable<int> starts)
    {
        var dist = starts.ToDictionary(light => light, _ => 0);
        var pending = new Queue<int>(dist.Keys);
        while (pending.TryDequeue(out var light))
        {
            foreach (int neighbor in connections[light].Where(neighbor => dist.TryAdd(neighbor, dist[light] + 1)))
            {
                pending.Enqueue(neighbor);
            }
        }

        return dist;
    }
}

