namespace MauiAppEventos.Views;

public partial class About : ContentPage
{
    public About()
    {
        InitializeComponent();
    }

    private void Button_Voltar(object sender, EventArgs e)
    {
        try
        {
            Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }
}