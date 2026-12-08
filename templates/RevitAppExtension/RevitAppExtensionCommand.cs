using RevitAppFramework.Extensions;
using RevitAppFramework.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Revit.Themes;

namespace RevitAppExtension;

public class RevitAppExtensionCommand : IRevitExtension<RevitAppExtensionArgs>
{
    public IExtensionResult Run(IRevitExtensionContext context, RevitAppExtensionArgs args, CancellationToken cancellationToken)
    {
        var document = context.UIApplication.ActiveUIDocument?.Document;

        if (document is null)
            return Result.Text.Failed("Revit has no active model open");

        // Read Revit's palette on the host thread before starting the window's dispatcher.
        var palette = RevitThemeService.GetCurrentPalette();
        var provider = ServiceFactory.Create(context.UIApplication, services =>
        {
            services.AddSingleton(palette);
            services.RegisterAppServices(args);
        });

        WindowHandler.ShowWindow<MainWindow>(provider, context.UIApplication.MainWindowHandle);
        return Result.Text.Succeeded("Application was started");
    }
}
