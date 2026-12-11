namespace Beacon.Core.Tests.Commands.Behavior;

public class RunBehaviorTests
{
    private readonly List<string> _calls = [];
    private readonly Orc _orc = new();
    private readonly RunBehavior _run = new();

    private EnemyBehaviorState State(string name, int staminaCost = 0) => new(
        behavior: new Recording(name, _calls),
        staminaCost
    );

    private static void Lead(EnemyBehaviorState from, EnemyBehaviorState to, int priority = 0, bool open = true) =>
        from.Transitions.Add(new BehaviorTransition(Next: to, Condition: _ => open, priority));

    private void Run(EnemyBehaviorState initial, int steps)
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
        a.Transitions.Add(new BehaviorTransition(Next: b, Condition: _ => open, Priority: 0));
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
        Lead(from: a, to: State(name: "costly", staminaCost: 5));
        _orc.Stamina = stamina;

        Run(initial: a, steps: 1);

        Assert.Equal(expected: last, actual: _calls[^1]);
    }

    [Fact]
    public void ATransitionToTheSameStateExitsAndEntersItAgain()
    {
        var a = State("a");
        Lead(from: a, to: a);

        Run(initial: a, steps: 1);

        Assert.Equal(expected: ["enter a", "exit a", "enter a"], actual: _calls);
    }

    private sealed class Recording(string name, List<string> calls) : IBehaviorState
    {
        public void OnStateEnter(IEnemy enemy) => calls.Add($"enter {name}");

        public void OnStateUpdate(IEnemy enemy) => calls.Add($"update {name}");

        public void OnStateExit(IEnemy enemy) => calls.Add($"exit {name}");
    }
}
