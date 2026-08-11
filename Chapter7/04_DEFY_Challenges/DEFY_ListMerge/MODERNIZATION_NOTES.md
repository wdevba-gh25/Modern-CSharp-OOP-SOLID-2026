# Modernization notes

The original project included an Entity Framework package although its source did not require persistence. The project name did not define whether duplicates or ordering should be preserved.

The 2026 version makes a conservative assumption: merge two sequences, keep the first occurrence of each item, and preserve encounter order. It is generic and accepts a custom equality comparer when domain-specific equality is required.
