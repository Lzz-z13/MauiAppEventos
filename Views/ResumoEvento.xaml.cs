namespace MauiAppEventos.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento()
    {
        InitializeComponent();
    }

    // Volta para a raiz da pilha de navegação (tela de cadastro limpa)
    private async void btn_novo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
