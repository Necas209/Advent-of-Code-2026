using System.Numerics;
using DotNetExtensions.Collections;

namespace Day03;

public static class Challenges
{
    private static HashSet<Vector2> Parse(string input)
    {
        var width = input.IndexOf('\n');

        var positions = new HashSet<Vector2>();
        foreach (var (i, ch) in input.Where(c => c != '\n').Index())
        {
            if (ch != '#') continue;
            var x = i % width;
            var y = i / width;
            positions.Add(new Vector2(x, y));
        }

        return positions;
    }

    public static int Part1(string input)
    {
        var positions = Parse(input);
        var count = positions
            .Pairs()
            .Count(t =>
                PossibleCandidate(t.First, t.Second) &&
                positions.Contains(new Vector2(t.First.X, t.Second.Y)) &&
                positions.Contains(new Vector2(t.Second.X, t.First.Y)));
        return count / 2;
    }

    public static int Part2(string input)
    {
        var positions = Parse(input);
        var count = positions
            .Pairs()
            .Count(t =>
            {
                var (first, second) = t;
                var diagonal = second - first;
                var midpoint = (first + second) / 2;
                var halfPerpendicular = new Vector2(-diagonal.Y, diagonal.X) / 2;

                return positions.Contains(midpoint + halfPerpendicular) &&
                       positions.Contains(midpoint - halfPerpendicular);
            });
        return count / 2;
    }

    private static bool PossibleCandidate(Vector2 first, Vector2 second)
    {
        if (Vector2.EqualsAny(first, second))
            return false;

        var d = Vector2.Abs(first - second);
        return AlmostEqual(d.X, d.Y);
    }

    private static bool AlmostEqual(float a, float b) => MathF.Abs(a - b) < float.Epsilon;
}