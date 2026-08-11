# Liskov Substitution Principle

This project makes three distinctions visible:
1. A hierarchy can be polymorphic and poorly encapsulated.
2. A class can be well encapsulated without polymorphism.
3. An override can compile, dispatch correctly, and still violate LSP.

LSP evaluates observable behavior: preconditions, postconditions, invariants, errors, and essential effects. It isn't a rule about the `new` keyword.
