var content = await File.ReadAllTextAsync("input.txt");

var part1 = Day01.Challenges.Part1(content);
Console.WriteLine($"Part 1: {part1}");

var part2 = Day01.Challenges.Part2(content);
Console.WriteLine($"Part 2: {part2}");