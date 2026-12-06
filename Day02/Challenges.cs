namespace Day02;

public static class Challenges
{
    private static readonly int FullLength = Enum.GetValues<Color>().Length;

    public static int Part1(string input)
    {
        var previousColor = Color.Red;
        var colors = input.Select(ParseColor);

        var distance = 0;
        foreach (var color in colors)
        {
            distance += Distance(previousColor, color);
            previousColor = color;
        }

        return distance;
    }

    public static int Part2(string input)
    {
        var colors = input
            .Select(ParseColor)
            .CountBy(c => c)
            .ToDictionary();

        var distance = 0;
        var previousColor = Color.Red;

        while (colors.Count > 0)
        {
            var maxDistanceColor = colors.Keys.MaxBy(c => Distance(previousColor, c));
            distance += Distance(previousColor, maxDistanceColor);
            previousColor = maxDistanceColor;
            
            colors[maxDistanceColor]--;
            if (colors[maxDistanceColor] == 0)
                colors.Remove(maxDistanceColor);
        }

        return distance;
    }

    private static int Distance(Color prev, Color next)
        => next <= prev ? FullLength - (prev - next) : next - prev;

    private static Color ParseColor(char ch) => ch switch
    {
        'r' => Color.Red,
        'o' => Color.Orange,
        'y' => Color.Yellow,
        'g' => Color.Green,
        'b' => Color.Blue,
        'v' => Color.Violet,
        _ => throw new ArgumentException("Invalid color character", nameof(ch))
    };

    private enum Color
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet
    }
}