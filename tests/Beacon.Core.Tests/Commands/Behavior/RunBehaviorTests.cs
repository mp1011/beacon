namespace Beacon.Core.Tests.Commands.Behavior;

public class RunBehaviorTests
{
    private readonly List<string> _calls = [];
    private readonly Orc _orc = new();
    private readonly RunBehavior _run = new();

    private EnemyBehaviorState<Orc> State(string name, string? staminaAction = null) => new(
        behavior: new Recording(name, _calls),
        staminaAction
    );

    private static void Lead(EnemyBehaviorState<Orc> from, EnemyBehaviorState<Orc> to, int priority = 0, bool open = true) =>
        from.Transitions.Add(new BehaviorTransition<Orc>(Next: to, Condition: _ => open, priority));

    private void Run(EnemyBehaviorState<Orc> initial, int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _run.Execute(enemy: _orc, initial);
        }
    }

    [Fact]
    public void EntersTheInitialStateOnceThenUpdatesItEachStep()
    {
        Run(initial: State("a"), steps: 3);

        Assert.Equal(expected: ["enter a", "update a", "update a"], actual: _calls);
    }

    [Fact]
    public void UpdatesThenExitsAndEntersWhenATransitionOpens()
    {
        var a = State("a");
        var b = State("b");
        var open = false;
        a.Transitions.Add(new BehaviorTransition<Orc>(Next: b, Condition: _ => open, Priority: 0));
        Run(initial: a, steps: 1);
        open = true;

        Run(initial: a, steps: 2);

        Assert.Equal(expected: ["enter a", "update a", "exit a", "enter b", "update b"], actual: _calls);
        Assert.Same(expected: b, actual: _orc.CurrentState);
    }

    [Theory]
    [InlineData(1, 2, "c")]
    [InlineData(2, 1, "b")]
    public void TheHighestPriorityOpenTransitionWins(int priorityB, int priorityC, string winner)
    {
        var a = State("a");
        Lead(from: a, to: State("b"), priorityB);
        Lead(from: a, to: State("c"), priorityC);
        Lead(from: a, to: State("closed"), priority: 9, open: false);

        Run(initial: a, steps: 1);

        Assert.Equal(expected: $"enter {winner}", actual: _calls[^1]);
    }

    [Theory]
    [InlineData(4, "enter a")]
    [InlineData(5, "enter costly")]
    public void AStateNeedsItsStaminaCostToBeEntered(int stamina, string last)
    {
        var a = State("a");
        Lead(from: a, to: State(name: "costly", staminaAction: "swing"));
        _orc.StaminaCosts["swing"] = 5;
        _orc.Stamina = stamina;

        Run(initial: a, steps: 1);

        Assert.Equal(expected: last, actual: _calls[^1]);
    }

    [Fact]
    public void EnteringAStateSpendsItsCost()
    {
        var a = State("a");
        Lead(from: a, to: State(name: "costly", staminaAction: "swing"));
        _orc.StaminaCosts["swing"] = 5;
        _orc.Stamina = 7;

        Run(initial: a, steps: 1);

        Assert.Equal(expected: 2, actual: _orc.Stamina);
    }

    [Fact]
    public void AnActionTheEnemyHasNoCostForIsFree()
    {
        var a = State("a");
        Lead(from: a, to: State(name: "free", staminaAction: "swing"));
        _orc.Stamina = 0;

        Run(initial: a, steps: 1);

        Assert.Equal(expected: ("enter free", 0), actual: (_calls[^1], _orc.Stamina));
    }

    [Fact]
    public void ATransitionToTheSameStateExitsAndEntersItAgain()
    {
        var a = State("a");
        Lead(from: a, to: a);

        Run(initial: a, steps: 1);

        Assert.Equal(expected: ["enter a", "exit a", "enter a"], actual: _calls);
    }

    private sealed class Recording(string name, List<string> calls) : IBehaviorState<IEnemy>
    {
        public void OnStateEnter(IEnemy enemy) => calls.Add($"enter {name}");

        public void OnStateUpdate(IEnemy enemy) => calls.Add($"update {name}");

        public void OnStateExit(IEnemy enemy) => calls.Add($"exit {name}");
    }
}
