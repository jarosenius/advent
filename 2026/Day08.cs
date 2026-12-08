using System.Collections.Generic;
using Advent.Common;

namespace Advent._2026;

[AoC(2026)]
public class Day08() : Day(8, 2026)
{
    private const long Part2PasswordStartOffset = 100_000_000_000_000;

    public override object Part1(List<string> input) => GeneratePassword(input, 0);

    public override object Part2(List<string> input) => GeneratePassword(input, Part2PasswordStartOffset);

    private static string GeneratePassword(List<string> input, long startOffset)
    {
        var (seed, passwordStart, passwordLength) = ParseParameters(input);
        var first = checked(passwordStart + startOffset - 1);
        var last = checked(first + passwordLength - 1);
        var final = FindStep(seed.Length, last);
        var password = new char[passwordLength];

        for (var index = 0; index < passwordLength; index++)
            password[index] = Find(seed, first + index, final);

        return new string(password);
    }

    private static (string Seed, long PasswordStart, int PasswordLength) ParseParameters(List<string> input)
    {
        var lines = input.ConvertAll(line => line.Trim());
        return (
            GetParameter(lines, 0),
            long.Parse(GetParameter(lines, 1)),
            int.Parse(GetParameter(lines, 2)));
    }

    private static long FindStep(long seedLength, long finalIndex)
    {
        long lower = 0;
        long upper = 1;
        while (LengthOf(seedLength, upper) <= finalIndex)
        {
            lower = upper;
            upper = checked(upper * 2);
        }

        while (lower + 1 < upper)
        {
            var middle = lower + (upper - lower) / 2;
            if (LengthOf(seedLength, middle) > finalIndex)
                upper = middle;
            else
                lower = middle;
        }

        return upper;
    }

    private static char Find(string seed, long index, long step)
    {
        var seedLength = (long)seed.Length;
        while (index >= seedLength && step > 0)
        {
            var lower = 1L;
            var upper = step;
            while (lower < upper)
            {
                var middle = lower + (upper - lower + 1) / 2;
                if (LengthOf(seedLength, middle - 1) <= index)
                    lower = middle;
                else
                    upper = middle - 1;
            }

            var previous = LengthOf(seedLength, lower - 1);
            var offset = index - previous;
            index = 2 * (lower - 1) - offset;
            step = lower - 1;
        }

        return seed[(int)index];
    }

    private static long LengthOf(long seedLength, long step)
    {
        var first = step;
        var second = step + 1;
        if ((first & 1) == 0)
            first /= 2;
        else
            second /= 2;

        if (first > (long.MaxValue - seedLength) / second)
            return long.MaxValue;
        return seedLength + first * second;
    }

    private static string GetParameter(List<string> lines, int index)
    {
        var line = lines[index];
        var separator = line.IndexOf(':');
        return (separator < 0 ? line : line[(separator + 1)..]).Trim();
    }
}

