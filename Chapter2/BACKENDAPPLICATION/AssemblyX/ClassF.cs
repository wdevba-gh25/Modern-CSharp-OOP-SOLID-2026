namespace AssemblyX;

// CLASSF
// ACCESSIBILITY AXIS: file.
//
// ClassF can only be named inside this ClassF.cs file.
file class ClassF
{
    public int fieldF1 = 70;

    public void MethodF1()
    {
        Console.WriteLine("ClassF.MethodF1(): file-local class.");
    }
}

// This public bridge lives in the same file as ClassF.
// Therefore it can create ClassF and demonstrate it to Program.cs without exposing the type.
public static class ClassFFileContext
{
    public static void ShowFileLocalClass()
    {
        ClassF objF = new();

        Console.WriteLine($"ClassF.fieldF1 = {objF.fieldF1}");
        objF.MethodF1();
    }
}
