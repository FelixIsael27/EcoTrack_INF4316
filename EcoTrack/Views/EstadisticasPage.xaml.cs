using EcoTrack.ViewsModels;

namespace EcoTrack.Views;

public partial class EstadisticasPage : ContentPage
{
    private readonly EstadisticasViewModel _viewModel;

    public EstadisticasPage(EstadisticasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // El gráfico se dibuja con un objeto del ViewModel y se redibuja cuando hay datos nuevos
        GraficoView.Drawable = viewModel.Grafico;
        viewModel.GraficoActualizado += () => GraficoView.Invalidate();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }

    private void AlAbrirMenu(object? sender, EventArgs e)
        => Shell.Current.FlyoutIsPresented = true;
}