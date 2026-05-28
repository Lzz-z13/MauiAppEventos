using MauiAppEventos.Views;

namespace MauiAppEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new CadastroEvento())
        {
            BarBackgroundColor = Color.FromArgb("#2980B9"),
            BarTextColor = Colors.White
        };
    }
}