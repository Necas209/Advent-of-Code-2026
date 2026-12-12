namespace Day04;

public static class Challenges
{
    public static int Part1(string input) => input.Split('\n').Sum(NumberOfInstructions);

    public static int Part2(string input) => NumberOfInstructions(input.Replace("\n", ""));

    public static int NumberOfInstructions(string line) =>
        Enumerable.Range(1, line.Length).First(p =>
        {
            for (var column = 0; column < p; column++)
            {
                var patternCh = line[column];
                for (var i = column + p; i < line.Length; i += p)
                {
                    var lineCh = line[i];
                    if (lineCh == '?')
                        continue;

                    if (patternCh == '?')
                        patternCh = lineCh;
                    else if (lineCh != patternCh)
                        return false;
                }
            }

            return true;
        });
}