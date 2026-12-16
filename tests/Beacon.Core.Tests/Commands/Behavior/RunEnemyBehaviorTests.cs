namespace Beacon.Core.Tests.Commands.Behavior;

public class RunEnemyBehaviorTests
{
    private const int MaxStamina = 10;

    private readonly Orc _orc = new() { MaxStamina = MaxStamina, Stamina = 2 * MaxStamina };
    private readonly JawBat _jawBat = new() { MaxStamina = MaxStamina, Stamina = 2 * MaxStamina };
    private readonly EnemyRoster _roster;

    public RunEnemyBehaviorTests()
    {
        _roster = TestRosters.Of(_orc);
        _roster.JawBats.Add(_jawBat);
    }

    [Fact]
    public void EveryEnemyOfEveryKindEntersItsOwnInitialState()
    {
        _orc.InitialState = new EnemyBehaviorState<Orc>(new DeathBehavior());
        _jawBat.InitialState = new EnemyBehaviorState<JawBat>(new DeathBehavior());

        TestEnemyBehaviors.Run(_roster).Execute();

        Assert.Same(expected: _orc.InitialState, actual: _orc.CurrentState);
        Assert.Same(expected: _jawBat.InitialState, actual: _jawBat.CurrentState);
    }

    [Fact]
    public void RegulatesEveryEnemysStaminaBeforeItsBehavior()
    {
        _orc.InitialState = new EnemyBehaviorState<Orc>(new DeathBehavior());
        _jawBat.InitialState = new EnemyBehaviorState<JawBat>(new DeathBehavior());

        TestEnemyBehaviors.Run(_roster).Execute();

        Assert.Equal(expected: (MaxStamina, MaxStamina), actual: (_orc.Stamina, _jawBat.Stamina));
    }

    [Fact]
    public void AnEnemyWithNoStateMachineIsASetupError()
    {
        _jawBat.InitialState = new EnemyBehaviorState<JawBat>(new DeathBehavior());

        Assert.Throws<InvalidOperationException>(() => TestEnemyBehaviors.Run(_roster).Execute());
    }
}
