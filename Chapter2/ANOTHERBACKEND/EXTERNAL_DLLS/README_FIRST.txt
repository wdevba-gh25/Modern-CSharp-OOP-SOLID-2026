EXTERNAL_DLLS FOLDER
====================

This folder starts without DLLs.

Manual sequence:

1. Open BACKENDAPPLICATION/BackendApplication.slnx.
2. Build AssemblyX and AssemblyZ in Release.
3. Copy AssemblyX.dll and AssemblyZ.dll to this folder.
4. Open ANOTHERBACKEND/AnotherBackend.slnx.
5. Add both DLLs as references to the AssemblyEX1 project.
6. Compare the resulting csproj with:
   AssemblyEX1/AssemblyEX1.csproj.AFTER_REFERENCES.txt
7. Build and run AssemblyEX1.

A reference allows public types from the referenced assembly to be named.
It does not allow internal or file-local types to be named.
