using MauiAppEventos.Views;

namespace MauiAppEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Usa NavigationPage para habilitar Navigation.PushAsync
        MainPage = new NavigationPage(new CadastroEvento())
        {
            BarBackgroundColor = Color.FromArgb("#2980B9"),
            BarTextColor = Colors.White
        };
    }
}
