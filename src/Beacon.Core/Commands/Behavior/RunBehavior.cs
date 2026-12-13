namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// One fixed step of an enemy's state machine: updates the current state, then takes the highest-priority open
/// transition whose state the enemy has the stamina for; entering a state spends its cost. At most one transition per step. A state is not updated on the
/// step it is entered; on the enemy's first step the initial state is entered instead of updated.
/// </summary>
public sealed class RunBehavior
{
    public void Execute(IEnemy enemy, EnemyBehaviorState initial)
    {
        if (enemy.CurrentState is { } current)
        {
            current.Behavior.OnStateUpdate(enemy);
        }
        else
        {
            current = Enter(enemy, state: initial);
        }

        var next = current.Transitions
            .Where(transition => enemy.Stamina >= enemy.StaminaCostOf(transition.Next) && transition.Condition(enemy))
            .MaxBy(transition => transition.Priority);
        if (next is null)
        {
            return;
        }

        current.Behavior.OnStateExit(enemy);
        Enter(enemy, state: next.Next);
    }

    private static EnemyBehaviorState Enter(IEnemy enemy, EnemyBehaviorState state)
    {
        enemy.CurrentState = state;
        enemy.Stamina -= enemy.StaminaCostOf(state);
        state.Behavior.OnStateEnter(enemy);
        return state;
    }
}
