# Coding Guidelines

We distinguish between `Models`, `Commands`, and `Interfaces`

- Models are stateful, ideally POCO.
    - Computed properties are permitted but should be limited only to very simple operations.
    - group similar models by folder structure. Do not rely purely on names for organization.
    - Models representing game state can be registered by the dependency injection framework to be given to Commands

- Commands are stateless and dependency injected
    - a command has only a single public method called "execute". The name of the class signifies what the command does.
    - in terms of nomenclature we don't care to distinguish "queries" from "commands".
    - no "Service" classes. Group related commands using folder structure.

- Interfaces are how common behaviors can be given to models.
    - the model class itself defines the state
    - favor heirarchical interfaces. Example: an interface representing an object with position, and a derived interface representing an object with position and motion

# Unit Test Guidelines
- follow the pattern in which the test project mirrors the structure of the system under test
- Models only require tests if they have computed properties. Otherwise, all testing occurs through Commands