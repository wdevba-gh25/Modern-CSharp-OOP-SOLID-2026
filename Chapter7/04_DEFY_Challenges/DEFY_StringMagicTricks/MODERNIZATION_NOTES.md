# Modernization notes

The original project correctly noticed that “reverse characters” and “reverse the order of words” are different operations. Its explanation was preserved as a cohesion decision, but the implementation and naming were modernized.

The 2026 version validates null input, constructs the reversed-character result without repeated string concatenation, and uses standard sequence operations for word order. No single ambiguous `Reverse` method is introduced.
