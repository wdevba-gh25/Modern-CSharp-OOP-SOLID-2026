# Dependency injection methods

- Constructor injection: mandatory dependency for the object's useful lifetime.
- Property injection: genuinely optional dependency or framework-controlled construction.
- Method injection: dependency needed for one operation.
- `required` property: compile-time initialization contract, not a universal replacement for constructor injection.

Service Locator is intentionally excluded as an injection method because the object actively resolves hidden dependencies.
