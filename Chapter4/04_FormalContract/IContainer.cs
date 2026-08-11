namespace InterfaceJourneyApp.FormalContract;

// Nominal contract: declares WHICH operations a container must provide.
public interface IContainer
{
    void Put(int value);

    int Remove();
}
