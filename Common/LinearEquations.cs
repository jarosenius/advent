using System;
using System.Collections.Generic;
using System.Linq;

namespace Advent.Common
{
    public static class LinearEquations
    {
        public static (long A, long B) Solve((long X, long Y) a, (long X, long Y) b, (long A, long B) Target)
        {
            // aX + bY = c
            // a.X*X + b.X*Y = Prize.X
            // a.Y*X + b.Y*Y = Prize.Y
            // X = (Prize.X-b.X*Y) / a.X
            // a.Y * (Prize.X - b.X*Y)/a.X + b.Y*Y = Prize.Y
            // (a.Y*Prize.X - a.Y*b.X*Y) / a.X + b.Y*Y = Prize.Y
            // (a.Y*Prize.X - a.Y*b.X*Y) + b.Y*a.X*Y = Prize.Y * a.X
            // Y = (Prize.Y * a.X - Prize.X*a.Y) / (b.Y*a.X - b.X*a.Y)
            long Y = (Target.B * a.X - Target.A * a.Y) / (b.Y * a.X - b.X * a.Y);
            long X = (Target.A - b.X * Y) / a.X;

            if (X * a.X + Y * b.X == Target.A && X * a.Y + Y * b.Y == Target.B)
                return (X, Y);
            else
                return (-1, -1);
        }

        public static Fraction[] SolveRational(
            IReadOnlyList<(Dictionary<int, Fraction> Coefficients, Fraction[] Constants)> equations,
            int variableCount,
            int targetVariable)
        {
            ArgumentNullException.ThrowIfNull(equations);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(variableCount);
            if (targetVariable < 0 || targetVariable >= variableCount)
                throw new ArgumentOutOfRangeException(nameof(targetVariable));
            if (equations.Count == 0)
                throw new ArgumentException("At least one equation is required.", nameof(equations));

            var constantCount = equations[0].Constants?.Length
                ?? throw new ArgumentException("Equation constants cannot be null.", nameof(equations));
            if (constantCount == 0)
                throw new ArgumentException("At least one right-hand side is required.", nameof(equations));

            var rows = new List<RationalEquation>(equations.Count);
            foreach (var (coefficients, constants) in equations)
            {
                if (coefficients == null || constants == null || constants.Length != constantCount)
                    throw new ArgumentException("Equations must have coefficients and equally sized right-hand sides.", nameof(equations));
                if (coefficients.Keys.Any(index => index < 0 || index >= variableCount))
                    throw new ArgumentException("A coefficient has an invalid variable index.", nameof(equations));

                rows.Add(new RationalEquation(
                    coefficients.Where(pair => !pair.Value.IsZero).ToDictionary(),
                    (Fraction[])constants.Clone()));
            }

            var pivots = new Dictionary<int, int>();
            var nextRow = 0;
            for (var column = 0; column < variableCount && nextRow < rows.Count; column++)
            {
                var selectedRow = -1;
                for (var row = nextRow; row < rows.Count; row++)
                {
                    if (rows[row].Coefficients.ContainsKey(column))
                    {
                        selectedRow = row;
                        break;
                    }
                }

                if (selectedRow < 0)
                    continue;

                (rows[nextRow], rows[selectedRow]) = (rows[selectedRow], rows[nextRow]);
                var pivot = rows[nextRow];
                Scale(pivot, Fraction.One / pivot.Coefficients[column]);

                for (var row = 0; row < rows.Count; row++)
                {
                    if (row != nextRow && rows[row].Coefficients.TryGetValue(column, out var factor))
                        AddScaled(rows[row], pivot, -factor);
                }

                pivots.Add(column, nextRow++);
            }

            if (rows.Any(row => row.Coefficients.Count == 0 && row.Constants.Any(value => !value.IsZero)))
                throw new InvalidOperationException("Conflicting constraints.");
            if (!pivots.TryGetValue(targetVariable, out var targetRow)
                || rows[targetRow].Coefficients.Count != 1)
                throw new InvalidOperationException("The target variable cannot be uniquely resolved.");

            return rows[targetRow].Constants;
        }

        private static void Scale(RationalEquation equation, Fraction factor)
        {
            foreach (var index in equation.Coefficients.Keys.ToList())
            {
                var value = equation.Coefficients[index] * factor;
                if (value.IsZero)
                    equation.Coefficients.Remove(index);
                else
                    equation.Coefficients[index] = value;
            }

            for (var i = 0; i < equation.Constants.Length; i++)
                equation.Constants[i] *= factor;
        }

        private static void AddScaled(RationalEquation target, RationalEquation source, Fraction factor)
        {
            foreach (var (index, coefficient) in source.Coefficients)
            {
                var sum = target.Coefficients.TryGetValue(index, out var existing)
                    ? existing + coefficient * factor
                    : coefficient * factor;
                if (sum.IsZero)
                    target.Coefficients.Remove(index);
                else
                    target.Coefficients[index] = sum;
            }

            for (var i = 0; i < target.Constants.Length; i++)
                target.Constants[i] += source.Constants[i] * factor;
        }

        private sealed record RationalEquation(Dictionary<int, Fraction> Coefficients, Fraction[] Constants);
    }
}
