namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseStaminaBandsTests
{
    private readonly StaminaBands _bands = new();

    private void Parse(string json) => new ParseStaminaBands(_bands).Execute(json);

    [Fact]
    public void ReadsTheBandsInOrderWithAnUnboundedLastBand()
    {
        Parse("""{ "bands": [ { "upToDistance": 5, "limit": 10 }, { "upToDistance": 12.5, "limit": 20 }, { "limit": 30 } ] }""");

        Assert.Equal(
            expected: [
                new StaminaBand(UpToDistance: 5, Limit: 10),
                new StaminaBand(UpToDistance: 12.5f, Limit: 20),
                new StaminaBand(UpToDistance: null, Limit: 30)
            ],
            actual: _bands.Bands
        );
    }

    [Fact]
    public void ReplacesBandsReadBefore()
    {
        Parse("""{ "bands": [ { "limit": 1 } ] }""");
        Parse("""{ "bands": [ { "limit": 2 } ] }""");

        Assert.Equal(expected: [new StaminaBand(UpToDistance: null, Limit: 2)], actual: _bands.Bands);
    }

    [Theory]
    [InlineData("""{ "bands": [ { "upToDistance": 9, "limit": 10 }, { "upToDistance": 4, "limit": 20 } ] }""")]
    [InlineData("""{ "bands": [ { "limit": 10 }, { "upToDistance": 4, "limit": 20 } ] }""")]
    public void RejectsBoundsThatDoNotAscendOrAnUnboundedBandBeforeTheLast(string json)
    {
        Assert.Throws<FormatException>(() => Parse(json));
    }
}
