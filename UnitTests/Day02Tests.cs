using Day02;

namespace UnitTests;

public sealed class Day02Tests
{
    [Test]
    [Arguments("obbvb", 16)]
    [Arguments("roygbv", 11)]
    [Arguments("vbgyor", 30)]
    [Arguments("vvvvvv", 35)]
    public async ValueTask TestPart1(string input, int expected) =>
        await Assert.That(Challenges.Part1(input)).IsEqualTo(expected);
    
    [Test]
    [Arguments("rybryb", 32)]
    [Arguments("vrvbvg", 33)]
    [Arguments("groovyyoyo", 55)]
    [Arguments("roygbvroygbvroygbv", 103)]
    public async ValueTask TestPart2(string input, int expected) =>
        await Assert.That(Challenges.Part2(input)).IsEqualTo(expected);
}