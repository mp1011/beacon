namespace Beacon.Core.Tests.Commands.Behavior;

public class RunBehaviorTests
{
    private readonly List<string> _calls = [];
    private readonly Orc _orc = new();
    private readonly RunBehavior _run = new();

    private EnemyBehaviorState State(string name, int staminaCost = 0) => new(new Recording(name, _calls), staminaCost);

    private static void Lead(EnemyBehaviorState from, EnemyBehaviorState to, int priority = 0, bool open = true) =>
        from.Transitions.Add(new BehaviorTransition(to, _ => open, priority));

    private void Run(EnemyBehaviorState initial, int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _run.Execute(_orc, initial);
        }
    }

    [Fact]
    public void EntersTheInitialStateOnceThenUpdatesItEachStep()
    {
        Run(State("a"), 3);

        Assert.Equal(["enter a", "update a", "update a"], _calls);
    }

    [Fact]
    public void UpdatesThenExitsAndEntersWhenATransitionOpens()
    {
        var a = State("a");
        var b = State("b");
        var open = false;
        a.Transitions.Add(new BehaviorTransition(b, _ => open, 0));
        Run(a, 1);
        open = true;

        Run(a, 2);

        Assert.Equal(["enter a", "update a", "exit a", "enter b", "update b"], _calls);
        Assert.Same(b, _orc.CurrentState);
    }

    [Theory]
    [InlineData(1, 2, "c")]
    [InlineData(2, 1, "b")]
    public void TheHighestPriorityOpenTransitionWins(int priorityB, int priorityC, string winner)
    {
        var a = State("a");
        Lead(a, State("b"), priorityB);
        Lead(a, State("c"), priorityC);
        Lead(a, State("closed"), 9, open: false);

        Run(a, 1);

        Assert.Equal($"enter {winner}", _calls[^1]);
    }

    [Theory]
    [InlineData(4, "enter a")]
    [InlineData(5, "enter costly")]
    public void AStateNeedsItsStaminaCostToBeEntered(int stamina, string last)
    {
        var a = State("a");
        Lead(a, State("costly", staminaCost: 5));
        _orc.Stamina = stamina;

        Run(a, 1);

        Assert.Equal(last, _calls[^1]);
    }

    [Fact]
    public void ATransitionToTheSameStateExitsAndEntersItAgain()
    {
        var a = State("a");
        Lead(a, a);

        Run(a, 1);

        Assert.Equal(["enter a", "exit a", "enter a"], _calls);
    }

    private sealed class Recording(string name, List<string> calls) : IBehaviorState
    {
        public void OnStateEnter(IEnemy enemy) => calls.Add($"enter {name}");

        public void OnStateUpdate(IEnemy enemy) => calls.Add($"update {name}");

        public void OnStateExit(IEnemy enemy) => calls.Add($"exit {name}");
    }
}
