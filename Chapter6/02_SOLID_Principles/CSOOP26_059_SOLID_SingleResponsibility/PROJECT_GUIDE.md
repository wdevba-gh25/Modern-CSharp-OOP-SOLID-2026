# Single Responsibility Principle

SRP doesn't mean one method per class. It asks whether a unit groups a coherent responsibility and isolates independent reasons for change.

The split in this project follows policies:
- calculation;
- formatting;
- output destination;
- use-case coordination.

The goal is cohesion, not the smallest possible class count.
