namespace AssemblyX;

// CLASSA
// ACCESSIBILITY AXIS: public.
// CAPABILITY AXIS: abstract.
//
// It cannot be instantiated directly.
// Yes can be used as a base class, incluso from another assembly
// that references AssemblyX.dll.
public abstract class ClassA
{
    public int fieldA1 = 10;

    // The abstract class declares the operation without providing a body.
    public abstract void MethodA1();
}
