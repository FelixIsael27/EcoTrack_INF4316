using EcoTrack.ViewsModels;

namespace EcoTrack.Views;

public partial class RegistroUsuarioPage : ContentPage
{
    public RegistroUsuarioPage(RegistroUsuarioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}