using Day02;

var input = await File.ReadAllTextAsync("input.txt");

Console.WriteLine($"Part 1: {Challenges.Part1(input)}");

Console.WriteLine($"Part 2: {Challenges.Part2(input)}");