using Xunit;

namespace Zsr.Tuse.UI.Tests;

[CollectionDefinition("WPF Collection")]
public class WpfTestCollection : ICollectionFixture<WpfTestFixture>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}

public class WpfTestFixture
{
    public WpfTestFixture()
    {
        // Ensure we're running on STA thread for WPF tests
        if (System.Threading.Thread.CurrentThread.GetApartmentState() != System.Threading.ApartmentState.STA)
        {
            System.Threading.Thread.CurrentThread.SetApartmentState(System.Threading.ApartmentState.STA);
        }
    }
}