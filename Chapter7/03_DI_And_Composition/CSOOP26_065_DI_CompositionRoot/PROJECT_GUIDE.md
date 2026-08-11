# Composition Root

## Flow
1. The entry point chooses concrete implementations.
2. It builds the object graph.
3. High-level application code receives abstractions through constructors.
4. Domain/application services don't query a container or global registry.

A DI container can automate this assembly, but it doesn't change the design rule. Container access should remain at the composition boundary.
