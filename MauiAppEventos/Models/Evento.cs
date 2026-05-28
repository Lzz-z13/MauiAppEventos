namespace MauiAppEventos.Models;

public class Evento
{
    public string NomeEvento { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public int QntParticipantes { get; set; }
    public string Local { get; set; }
    public decimal CustoPorParticipante { get; set; }

    public TimeSpan Duracao => DataTermino - DataInicio;

    public int DuracaoEmDias
    {
        get => DataTermino.Subtract(DataInicio).Days;
    }

    public decimal CustoTotal => (QntParticipantes * CustoPorParticipante) * DuracaoEmDias;
}
