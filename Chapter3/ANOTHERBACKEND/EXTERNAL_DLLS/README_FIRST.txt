EXTERNAL_DLLS FOLDER
====================

This folder starts without DLLs.

MANUAL SEQUENCE
---------------

1. Open BACKENDAPPLICATION/BackendApplication.slnx.
2. Build the solution in Release.
3. Copy AssemblyX.dll and AssemblyZ.dll to this folder.
4. Open ANOTHERBACKEND/AnotherBackend.slnx.
5. Add both DLLs as references to AssemblyEX1.
6. Compare the project with:
   AssemblyEX1/AssemblyEX1.csproj.AFTER_REFERENCES.txt
7. Build and run AssemblyEX1.

A reference makes the assembly resolvable.
It does not change the accessibility levels of nested classes.
