using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Advent.y2026;

[AoC(2026)]
public partial class Day05() : Day(5, 2026)
{
    public override object Part1(List<string> input)
    {
        var buttons = ParseButtons(input);
        var reachable = new HashSet<BigInteger> { BigInteger.Zero };
        var current = new HashSet<BigInteger> { BigInteger.Zero };

        for (var press = 0; press < 3; press++)
        {
            var next = new HashSet<BigInteger>();
            foreach (var value in current)
                foreach (var button in buttons)
                    next.Add(button(value));

            reachable.UnionWith(next);
            current = next;
        }

        return reachable.Aggregate(BigInteger.Zero, (sum, value) => sum + value);
    }
    public override object Part2(List<string> input)
    {
        var buttons = ParseButtons(input);
        var reachable = new HashSet<BigInteger> { BigInteger.Zero };
        var pending = new Queue<BigInteger>();
        pending.Enqueue(BigInteger.Zero);

        while (pending.TryDequeue(out var value))
        {
            foreach (var button in buttons)
            {
                var next = button(value);
                if (next <= 9999 && reachable.Add(next))
                    pending.Enqueue(next);
            }
        }

        return reachable.Aggregate(BigInteger.Zero, (sum, value) => sum + value);
    }

    private static Func<BigInteger, BigInteger>[] ParseButtons(List<string> input) =>
        [.. input.SelectMany(line => line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).Select(ParseButton)];

    private static Func<BigInteger, BigInteger> ParseButton(string button)
    {
        var match = ButtonsRegex().Match(button);
        if (!match.Success)
            throw new FormatException($"Invalid button: {button}");

        if (match.Groups[1].Success)
        {
            var digits = match.Groups[1].Value;
            return value => BigInteger.Parse(value + digits);
        }

        if (match.Groups[2].Success)
        {
            var factor = BigInteger.Parse(match.Groups[2].Value);
            return value => value * factor;
        }

        if (match.Groups[3].Success)
        {
            var divisor = BigInteger.Parse(match.Groups[3].Value);
            if (divisor.IsZero)
                throw new FormatException("A button cannot divide by zero.");
            return value => value / divisor;
        }

        if (match.Groups[4].Success)
        {
            var from = match.Groups[4].Value;
            var to = match.Groups[5].Value;
            return value => BigInteger.Parse(value.ToString().Replace(from, to));
        }

        if (match.Groups[6].Success)
            return ToOct;

        return value => value / 10;
    }

    private static BigInteger ToOct(BigInteger value)
    {
        var result = BigInteger.Zero;
        var place = BigInteger.One;
        while (value > 0)
        {
            result += value % 8 * place;
            value /= 8;
            place *= 10;
        }
        return result;
    }

    [GeneratedRegex(@"^\[(?:(\d+)|\*(\d+)|/(\d+)|(\d+)->(\d+)|(oct)|(bksp))\]$")]
    private static partial Regex ButtonsRegex();
}
