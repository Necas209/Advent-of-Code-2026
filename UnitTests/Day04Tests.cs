using Day04;

namespace UnitTests;

public sealed class Day04Tests
{
    [Test]
    public async ValueTask TestPart1()
    {
        const string input = """
                             rgbrgbrgbr
                             ?rv
                             o??v???y
                             ??bg?v??
                             ??b?????
                             ???
                             """;

        int[] instructions = [.. input.Split('\n').Select(Challenges.Part1)];

        await Assert.That(instructions).IsEquivalentTo([3, 2, 5, 4, 1, 1]);
    }

    [Test]
    public async ValueTask TestPart2()
    {
        const string input = """
                             rro??
                             ?g
                             ?g???
                             ??r?????
                             ??g?
                             ??
                             yy?v?o
                             ???v
                             b?g??
                             ?y??v?or
                             ????r?o
                             ??
                             ?????
                             ?r??v?r
                             """;

        var part2 = Challenges.Part2(input);
        await Assert.That(part2).IsEqualTo(16);
    }

    [Test]
    public async ValueTask TestLongWildcardPrefix()
    {
        var period = new string('r', 23) + "g";
        var input = new string('?', 24) + period + period;

        await Assert.That(Challenges.NumberOfInstructions(input)).IsEqualTo(24);
    }
}
