using RevitAppFramework.Resources;
using System.Windows;
using Revit.Themes;
using RevitAppExtension.Resources;
using Wpf.Ui.Controls;

namespace RevitAppExtension;

public partial class MainWindow : FluentWindow
{
    public MainWindow(IServiceProvider serviceProvider, IContentDialogService contentDialogService, ISnackbarService snackbarService,
        RevitPalette? palette = null)
    {
        var resources = GlobalResourceManager.ResourceDictionary;
        if (palette is not null && !SystemParameters.HighContrast)
            RevitThemeResources.Apply(resources, palette);

        var viewBindings = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/{GetType().Assembly.GetName().Name};component/Resources/ViewBindings.xaml")
        };
        resources.MergedDictionaries.Add(viewBindings);

        InitializeComponent();
        DataContext = this;
        NavView.SetServiceProvider(serviceProvider);
        Loaded += MainWindow_Loaded;
        contentDialogService.SetDialogHost(this.RootContentDialogPresenter);
        snackbarService.SetSnackbarPresenter(SnackbarPresenter);
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        this.Loaded -= MainWindow_Loaded;

        try
        {
            NavView.AttachGlobalResourcesToNavigationView();

            if (NavView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault(x => x.TargetPageType is not null) is { } navViewItem)
                NavView.Navigate(navViewItem.TargetPageType!);
        }
        catch (Exception)
        {
        }
    }
}
