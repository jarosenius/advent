using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using Advent.Common;

namespace Advent._2026;

[AoC(2026)]
public class Day07() : Day(7, 2026)
{
    public override object Part1(List<string> input) => FindLocation(input, "SHOVEL");

    public override object Part2(List<string> input) => UsedExampleData ? null : FindLocation(input, "X");

    private static string FindLocation(List<string> input, string target)
    {
        var instr = ParseInstructions(input);
        var names = FindConnectedLocations(instr, target);
        var indices = names.Select((name, index) => (name, index))
            .ToDictionary(item => item.name, item => item.index);
        var equations = CreateEquations(instr, names, indices);
        var result = LinearEquations.SolveRational(equations, names.Count, indices[target]);
        return new FractionCoordinate(result[0], result[1]).ToString();
    }

    private static Dictionary<string, List<LocationDefinition>> ParseInstructions(List<string> input)
    {
        var instr = new Dictionary<string, List<LocationDefinition>>();
        foreach (var line in input)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 4 || parts[1] != "is")
                throw new FormatException($"Invalid location instruction: {line}");

            LocationDefinition location = parts[2] switch
            {
                "at" when parts.Length == 4 => new FixedLocation(ParseCoordinate(parts[3])),
                "between" when parts.Length == 6 && parts[4] == "and" =>
                    new MidpointLocation(parts[3], parts[5]),
                _ when parts.Length == 5 && parts[3] == "from" =>
                    new OffsetLocation(parts[4], ParseCoordinate(parts[2])),
                _ => throw new FormatException($"Invalid location instruction: {line}")
            };

            if (!instr.TryGetValue(parts[0], out var locations))
            {
                locations = [];
                instr.Add(parts[0], locations);
            }
            locations.Add(location);
        }

        return instr;
    }

    private static List<string> FindConnectedLocations(
        Dictionary<string, List<LocationDefinition>> instr,
        string target)
    {
        var connections = new Dictionary<string, HashSet<string>>();

        foreach (var (owner, locations) in instr)
        {
            foreach (var location in locations)
            {
                switch (location)
                {
                    case OffsetLocation offset:
                        Connect(owner, offset.From);
                        break;
                    case MidpointLocation midpoint:
                        Connect(owner, midpoint.First);
                        Connect(owner, midpoint.Second);
                        break;
                }
            }
        }

        var connected = new HashSet<string> { target };
        var remaining = new Stack<string>();
        remaining.Push(target);
        while (remaining.TryPop(out var location))
        {
            if (!connections.TryGetValue(location, out var neighbors))
                continue;
            foreach (var neighbor in neighbors.Where(connected.Add))
                remaining.Push(neighbor);
        }

        return connected.OrderBy(name => name, StringComparer.Ordinal).ToList();

        void Connect(string first, string second)
        {
            if (!connections.TryGetValue(first, out var firstConnections))
                connections[first] = firstConnections = [];
            if (!connections.TryGetValue(second, out var secondConnections))
                connections[second] = secondConnections = [];
            firstConnections.Add(second);
            secondConnections.Add(first);
        }
    }

    private static List<(Dictionary<int, Fraction> Coefficients, Fraction[] Constants)> CreateEquations(
        Dictionary<string, List<LocationDefinition>> instr,
        List<string> names,
        Dictionary<string, int> indices)
    {
        var equations = new List<(Dictionary<int, Fraction> Coefficients, Fraction[] Constants)>();

        foreach (var owner in names)
        {
            if (!instr.TryGetValue(owner, out var locations))
                continue;

            foreach (var location in locations)
            {
                var coefficients = new Dictionary<int, Fraction>();
                var rightX = Fraction.Zero;
                var rightY = Fraction.Zero;
                switch (location)
                {
                    case FixedLocation fixedLocation:
                        AddCoefficient(coefficients, owner, Fraction.One);
                        rightX = fixedLocation.Coordinate.X;
                        rightY = fixedLocation.Coordinate.Y;
                        break;

                    case OffsetLocation offset:
                        AddCoefficient(coefficients, owner, Fraction.One);
                        AddCoefficient(coefficients, offset.From, -Fraction.One);
                        rightX = offset.Offset.X;
                        rightY = offset.Offset.Y;
                        break;

                    case MidpointLocation midpointLocation:
                        AddCoefficient(coefficients, owner, Fraction.Two);
                        AddCoefficient(coefficients, midpointLocation.First, -Fraction.One);
                        AddCoefficient(coefficients, midpointLocation.Second, -Fraction.One);
                        break;
                }

                equations.Add((coefficients, [rightX, rightY]));
            }
        }

        return equations;

        void AddCoefficient(Dictionary<int, Fraction> coefficients, string name, Fraction value)
        {
            var index = indices[name];
            var sum = coefficients.TryGetValue(index, out var existing)
                ? existing + value
                : value;
            if (sum.IsZero)
                coefficients.Remove(index);
            else
                coefficients[index] = sum;
        }

    }

    private static FractionCoordinate ParseCoordinate(string value)
    {
        var parts = value.Split(',');
        if (parts.Length != 2)
            throw new FormatException($"Invalid coordinate: {value}");

        return new FractionCoordinate(
            new Fraction(BigInteger.Parse(parts[0], CultureInfo.InvariantCulture), BigInteger.One),
            new Fraction(BigInteger.Parse(parts[1], CultureInfo.InvariantCulture), BigInteger.One));
    }

    private abstract record LocationDefinition;
    private sealed record FixedLocation(FractionCoordinate Coordinate) : LocationDefinition;
    private sealed record OffsetLocation(string From, FractionCoordinate Offset) : LocationDefinition;
    private sealed record MidpointLocation(string First, string Second) : LocationDefinition;

}

