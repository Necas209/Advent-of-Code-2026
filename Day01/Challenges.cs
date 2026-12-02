using DotNetExtensions.Collections;

namespace Day01;

public static class Challenges
{
    private static int ThreeCommonProduct(string input, bool least)
    {
        var counter = input
            .Split('\n')
            .Select(int.Parse)
            .CountBy(x => x);

        var sorted = least
            ? counter.OrderBy(kvp => kvp.Value)
            : counter.OrderByDescending(kvp => kvp.Value);

        return sorted.Take(3).Select(kvp => kvp.Key).Product();
    }

    public static int Part1(string input) => ThreeCommonProduct(input, least: false);

    public static int Part2(string input) => ThreeCommonProduct(input, least: true);
}