# Modern C# & Object Oriented Programming 2026

This repository contains the Visual Studio 2026 laboratories, diagrams, and manual for **Modern C# & Object Oriented Programming 2026**.

**Author: Walter B.**

This material reflects a practical, progressive approach to learning modern C# and object-oriented programming through explanation, visual reasoning, compiler feedback, and executable Visual Studio laboratories.

The material is intentionally organized as a progressive learning path. Each chapter builds on concepts and visual conventions introduced earlier.

## 1. Download and extract the repository

Download the ZIP containing this repository and extract its contents under a short local root folder of your preference.

**Recommended root:**

```text
C:\CSharp26
```

Using a short root path also helps prevent Windows/MSBuild path-length problems with generated build files.

## 2. Open only the chapter you are studying

**Open only the repository chapter corresponding to the chapter you are studying at that moment.**

Working with one related chapter at a time prevents confusion and allows you to progress naturally in your comprehension of the topics.

This is especially important in Chapters 1–3. Those chapters intentionally reuse names such as `AssemblyX`, `AssemblyZ`, `AssemblyEX1`, `AssemblyX.dll`, and `AssemblyZ.dll`. The repeated names are deliberate: the same conceptual environment evolves while the question being studied changes.

When manually adding DLL references, always verify that the assemblies were built from the chapter you are currently studying.

## Manual

The manual is the primary learning narrative; the Visual Studio solutions and diagrams are its practical companion material.

```text
docs\manual\Modern CSharp and Object Oriented Programming 2026.pdf
```

The diagrams used by the manual are stored in:

```text
docs\diagrams
```

## Requirements

- Visual Studio 2026
- .NET 10 SDK
- Windows for the laboratory workflow shown in the manual

## Repository structure

### Chapter 1 — Access modifiers applied to class members

Open the two solutions in the order described by the manual:

```text
Chapter1\BACKENDAPPLICATION\BackendApplication.slnx
Chapter1\ANOTHERBACKEND\AnotherBackend.slnx
```

### Chapter 2 — Class types, accessibility, and class capabilities

```text
Chapter2\BACKENDAPPLICATION\BackendApplication.slnx
Chapter2\ANOTHERBACKEND\AnotherBackend.slnx
```

### Chapter 3 — Access modifiers applied to nested classes

```text
Chapter3\BACKENDAPPLICATION\BackendApplication.slnx
Chapter3\ANOTHERBACKEND\AnotherBackend.slnx
```

### Chapter 4 — Modern C# interfaces

```text
Chapter4\Chapter4.slnx
```

### Chapter 5 — Generics and static interface contracts

```text
Chapter5\Chapter5.slnx
```

### Chapter 6 — Modern SOLID principles

```text
Chapter6\Chapter6.slnx
```

### Chapter 7 — Dependency injection, composition, object graphs, and DEFY challenges

```text
Chapter7\Chapter7.slnx
```

## Chapters 1–3: referenced DLL workflow

The `ANOTHERBACKEND\EXTERNAL_DLLS` folders intentionally start without the referenced assemblies.

Follow the chapter instructions in the manual and the local `README_FIRST.txt` file:

1. Build the corresponding `BACKENDAPPLICATION` solution.
2. Copy the required `AssemblyX.dll` and `AssemblyZ.dll` produced by that chapter.
3. Place them in that same chapter's `ANOTHERBACKEND\EXTERNAL_DLLS` folder.
4. Open `AnotherBackend.slnx`.
5. Add the DLL references as instructed.
6. Build, run, and compare the observed result with the manual.

Do not mix DLLs produced by different chapters even though the assembly filenames are intentionally the same.

## Suggested study workflow

1. Read the corresponding manual section.
2. Open only that chapter's Visual Studio solution or solutions.
3. Observe the diagram and identify the relevant relationships.
4. Predict what should compile or happen.
5. Build or run the example in Visual Studio.
6. Read the compiler result or runtime result.
7. Infer the rule and continue with the next case.

## About the author

**Walter B.** — Software engineer with applied experience in Microsoft .NET technologies and modern software design.
