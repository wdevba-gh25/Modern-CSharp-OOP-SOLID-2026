using GenericInterfacesApp.Shared;

namespace GenericInterfacesApp.TypeInformation;

internal static class TypeInformationTour
{
    public static void Run()
    {
        TourHeader.Print("6.17", "Compile-time inference, runtime type and pattern matching");

        IMessage message = new TextMessage("hello");

        Console.WriteLine($"Static variable type written in code: {nameof(IMessage)}");
        Console.WriteLine($"Runtime object type from GetType(): {message.GetType().Name}");

        // T is explicitly IMessage, while the runtime object is TextMessage.
        TypeInspector.Inspect<IMessage>(message);

        // The pattern checks the runtime object and creates a TextMessage variable.
        if (message is TextMessage text)
        {
            Console.WriteLine($"Pattern variable static type: {nameof(TextMessage)}");
            Console.WriteLine($"Text-specific member: {text.Text}");
        }

        Console.WriteLine("dynamic is different: it delays member binding until runtime.");
    }
}
