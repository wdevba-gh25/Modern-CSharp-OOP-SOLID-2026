# Modernization notes

The 2013 project generated an Entity Framework 6 model and depended on a local database, but its identifiable challenge was filtering people by age with LINQ. That database made the exercise non-deterministic and difficult to run.

The 2026 version assumes the intended task is: calculate each age correctly at a fixed reference date, filter an inclusive age range, and order the result. It uses `DateOnly`, an explicit age calculation, and in-memory data. No persistence behavior is claimed or simulated.
