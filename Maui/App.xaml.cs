using Microsoft.Extensions.DependencyInjection;

namespace Maui;

public partial class App(IServiceProvider services) : Microsoft.Maui.Controls.Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(services.GetRequiredService<MainPage>());
    }
}