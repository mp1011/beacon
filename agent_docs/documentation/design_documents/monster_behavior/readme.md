# Enemy Behavior
Enemy Behavior is made of composable "states" which fit together in a state machine.

# Context 
Stamina mechanic: agent_docs\documentation\design_documents\monster_difficulty_scaling\stamina_mechanic.md

# Model
- Enemy behavior is a finite state machine. States may be generic like "walk toward player" or unique to a specific enemy.

- BehaviorState
    - represents a behavior, detached from any specific FSM or enemy
    - the object itself is stateless
    - OnStateEnter: Single frame behavior when an enemy first enters this state
    - OnStateUpdate: Behavior once per frame, after OnStateEnter, while the enemy is in this state
    - OnStateExit: Single frame behavior when an enemy exits this state

- EnemyBehaviorState
    - represents a specific node in an enemy's FSM
    - the object itself is stateless
    - BehaviorState - contains the actual implementation
    - Stamina Cost: the enemy must have at least this much stamina to enter this state
    - Transitions: Which states are reachable from this state.
        - Next State: EnemyBehaviorState to go to
        - Condition: must return true before enemy can go into this state
        - Priority: When multiple possible states are eligible, highest priority wins. Equal priority has no guarantee either way

# Behavior Loop
1. Run OnStateUpdate on the enemy's current state
2. Check the transitions to see if any are eligible. If so,
    - run OnStateExist on the current state
    - run OnStateEnter on the new state
