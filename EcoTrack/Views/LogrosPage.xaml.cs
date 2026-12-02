using EcoTrack.ViewsModels;

namespace EcoTrack.Views;

public partial class LogrosPage : ContentPage
{
    private readonly LogrosViewModel _viewModel;

    public LogrosPage(LogrosViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }

    private void AlAbrirMenu(object? sender, EventArgs e)
        => Shell.Current.FlyoutIsPresented = true;
}