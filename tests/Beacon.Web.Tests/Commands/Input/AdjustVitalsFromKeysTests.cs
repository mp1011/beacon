namespace Beacon.Web.Tests.Commands.Input;

public class AdjustVitalsFromKeysTests
{
    private readonly PlayerVitals _vitals = new() { Health = 2, MaxHealth = 4, LightCharges = 5 };

    private void Frame(KeyboardKey[] held, params KeyboardKey[] pressed) =>
        new AdjustVitalsFromKeys(new AdjustPlayerHealth(_vitals))
            .Execute(isDown: held.Contains, isPressed: pressed.Contains);

    [Theory]
    [InlineData(KeyboardKey.RightAlt, KeyboardKey.Minus, 1)]
    [InlineData(KeyboardKey.LeftAlt, KeyboardKey.KpSubtract, 1)]
    [InlineData(KeyboardKey.RightAlt, KeyboardKey.Equal, 3)]
    [InlineData(KeyboardKey.LeftAlt, KeyboardKey.KpAdd, 3)]
    public void AltWithMinusOrPlusStepsOnlyTheHealth(KeyboardKey alt, KeyboardKey key, int health)
    {
        Frame([alt, key], key);

        Assert.Equal(expected: (health, 5), actual: (_vitals.Health, _vitals.LightCharges));
    }

    [Fact]
    public void WithoutAltOrAFreshPressNothingChanges()
    {
        Frame([KeyboardKey.Minus], KeyboardKey.Minus);
        Frame([KeyboardKey.RightAlt, KeyboardKey.Minus]);

        Assert.Equal(expected: (2, 5), actual: (_vitals.Health, _vitals.LightCharges));
    }
}
