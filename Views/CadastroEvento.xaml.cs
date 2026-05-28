using MauiAppEventos.Models;

namespace MauiAppEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();

        // Define datas mínimas e máximas
        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = DateTime.Now.AddYears(2);

        dtpck_termino.MinimumDate = dtpck_inicio.Date.AddDays(1);
        dtpck_termino.MaximumDate = dtpck_inicio.Date.AddYears(1);
    }

    // Atualiza o label do Stepper de participantes
    private void stp_participantes_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int valor = (int)e.NewValue;
        lbl_participantes.Text = valor == 1 ? "1 participante" : $"{valor} participantes";
    }

    // Ajusta a data mínima de término conforme a data de início selecionada
    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DateTime dataSelecionada = e.NewDate;
        dtpck_termino.MinimumDate = dataSelecionada.AddDays(1);
        dtpck_termino.MaximumDate = dataSelecionada.AddYears(1);

        // Garante que a data de término nunca fique antes da de início
        if (dtpck_termino.Date <= dataSelecionada)
            dtpck_termino.Date = dataSelecionada.AddDays(1);
    }

    // Botão de cadastro
    private async void btn_cadastrar_Clicked(object sender, EventArgs e)
    {
        // Validações
        if (string.IsNullOrWhiteSpace(ent_nome.Text))
        {
            await DisplayAlert("Campo obrigatório", "Por favor, informe o nome do evento.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ent_local.Text))
        {
            await DisplayAlert("Campo obrigatório", "Por favor, informe o local do evento.", "OK");
            return;
        }

        if (dtpck_termino.Date <= dtpck_inicio.Date)
        {
            await DisplayAlert("Data inválida", "A data de término deve ser posterior à data de início.", "OK");
            return;
        }

        if (!decimal.TryParse(ent_custo.Text, out decimal custo) || custo < 0)
        {
            await DisplayAlert("Valor inválido", "Por favor, informe um custo por participante válido.", "OK");
            return;
        }

        // Monta o objeto Evento
        Evento evento = new Evento
        {
            NomeEvento          = ent_nome.Text.Trim(),
            Local               = ent_local.Text.Trim(),
            DataInicio          = dtpck_inicio.Date,
            DataTermino         = dtpck_termino.Date,
            QntParticipantes    = (int)stp_participantes.Value,
            CustoPorParticipante = custo
        };

        // Navega para o resumo passando o evento via BindingContext
        await Navigation.PushAsync(new ResumoEvento
        {
            BindingContext = evento
        });
    }
}
