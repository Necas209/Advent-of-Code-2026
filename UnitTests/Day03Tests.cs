using Day03;

namespace UnitTests;

public sealed class Day03Tests
{
    [Test]
    [Arguments("#...#\n.....\n.....\n.....\n#...#", 1)]
    [Arguments(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [Arguments(".....\n.....\n.##..\n.##..\n.....", 1)]
    [Arguments("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [Arguments("#..#\n.##.\n.##.\n#..#", 2)]
    [Arguments("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [Arguments("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [Arguments(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [Arguments("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [Arguments("#####\n#####\n#####\n#####\n#####", 30)]
    public async ValueTask TestPart1(string input, int expected) =>
        await Assert.That(Challenges.Part1(input)).IsEqualTo(expected);
    
    [Test]
    [Arguments("#...#\n.....\n.....\n.....\n#...#", 1)]
    [Arguments(".#...\n....#\n.....\n#....\n...#.", 1)]
    [Arguments("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [Arguments("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    [Arguments("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [Arguments("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [Arguments("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [Arguments("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    public async ValueTask TestPart2(string input, int expected) =>
        await Assert.That(Challenges.Part2(input)).IsEqualTo(expected);
}