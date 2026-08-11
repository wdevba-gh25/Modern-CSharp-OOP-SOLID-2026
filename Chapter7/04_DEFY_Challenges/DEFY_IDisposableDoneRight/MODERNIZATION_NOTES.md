# Modernization notes

The 2013 project declared a custom interface named `IDisposable`, so it did not implement `System.IDisposable`. Its cleanup discussion also implied a finalizer without demonstrating a directly owned unmanaged resource.

The 2026 version uses the framework interface, owns two managed disposable objects, disposes them deterministically, makes repeated disposal harmless, and guards public operations after disposal. It intentionally does not add a finalizer. A finalizer is normally reserved for a type that directly owns unmanaged resources; in production code, such resources should usually be wrapped by `SafeHandle`.
