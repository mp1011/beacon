---
status: Ready for Review
---

# GOAL
Make code with multiple parameters more readable by using named parameters:

# Detail
Not like this:
myObject.Foo(15, "strawberry");

Like this:
myObject.Foo(units: 15, label: "strawberry")

If line is long, use this format:

myObject.Foo(
    units: 15,
    label: "strawberry",
    date: DateTime.Now 
)

# When To Apply
1. YES when there are multiple parameters
2. NO when there is only one parameter
3. NO if the name of the variable communicates the purpose
    This is fine: myObjects(units, label)
    This is overkill: myObject(units: units, label: label)

# Acceptance Criteria
1. Coding Guidelines agent documentation is updated
2. Guidelines are gated by mechanical check. Existing code is expected to fail
3. Code is adjust such that the check no longer fails

# Research
- A text match cannot do this check: it needs the parameter names, so it needs Roslyn's semantic model.
- A build-time analyzer covers every project (src, tools, tests) and runs under `run-checks.sh`, like IDE0130.
- Cases C# cannot express with names: expanded `params` arguments, arguments inside expression trees.

# Context
- `Directory.Build.props` attaches the analyzer to every project.
- `agent_docs/03_coding_guidelines.md`: where the rule is documented.

# Implementation Plan
1. `tools/Beacon.Analyzers`: BEA001 (argument needs a name), BEA002 (split a long or unevenly split call).
2. Mechanical choices for the open points in the rule:
   - "communicates the purpose": the argument's final identifier is the parameter name, or ends with it on a word boundary (`tileX` for `x`).
   - "long": over 120 characters.
   - numbered placeholder names (`val1`, `val2`) say nothing, so naming them is not required.
3. Attach it to all projects, then fix every violation.

# Testing Plan
`tests/Beacon.Analyzers.Tests` compiles source snippets, runs the analyzer and asserts on the reported diagnostics.

# Outcome
- Guidelines: "Named Arguments" section in `agent_docs/03_coding_guidelines.md`.
- Gate: BEA001 and BEA002 fail `dotnet build`. Checked with temporary violations in the web and PixelSnap projects.
- Existing code failed the gate and was adjusted; `run-checks.sh` passes with all tests.
- Judgement calls for review: the 120 character limit, the word-start substring match, stricter for one and two letter names, the numbered placeholder exemption, and applying the rule to test asserts.
