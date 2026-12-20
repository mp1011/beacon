---
status: In Progress
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# GOAL
Create test maps specifically to test one specific enemy, accessed with a special url

# Acceptance Criteria
1. The url `http://localhost:8000/enemy_test/{name}` brings the user to a test map for the enemy defined by "name"
    - name refers to the class name of that enemy actor. Examples include JawBat and Orc
2. The map itself looks like Test Map #3, and contains an instance of the enemy for each of the light level bands
3. The user can press right alt + r to restart the map. Help text indicating this displays on the bottom of the screen
4. The test map is available for the JawBat and Orc enemy types