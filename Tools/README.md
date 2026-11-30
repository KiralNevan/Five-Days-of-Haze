# Build tools

## YarnSpinner Unsafe patch (Unity 6000.3)

YarnSpinner 3.3.2 ships `Google.Protobuf` that references
`System.Runtime.CompilerServices.Unsafe` 4.0.4.1. Unity 6000.3's managed linker
cannot resolve that version and fails the Windows player build with `IL1010`.

The package disables its own `Unsafe` DLL on Unity 6, so the linker has no
assembly to resolve. Patch the package cache before building:

1. Close Unity.
2. Run:
   ```powershell
   powershell -ExecutionPolicy Bypass -File Tools/Patch-YarnSpinner-Unsafe.ps1
   ```
3. Reopen Unity and build.

The script downloads the 4.0.4.1 assembly from NuGet, replaces the package copies,
and removes the Unity 6 define constraint from the runtime DLL meta file. Re-run it
whenever the YarnSpinner package is re-resolved or the `Library` folder is deleted.

Remove this workaround when YarnSpinner or Unity ships a linker-compatible package.
