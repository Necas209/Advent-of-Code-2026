using Day01;

namespace UnitTests;

public sealed class Day01Tests
{
    private const string Input =
        """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Test]
    public async ValueTask TestPart1()
    {
        await Assert.That(Challenges.Part1(Input)).IsEqualTo(186276);
    }
    
    [Test]
    public async ValueTask TestPart2()
    {
        await Assert.That(Challenges.Part2(Input)).IsEqualTo(193050);
    }
}