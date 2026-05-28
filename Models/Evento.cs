namespace MauiAppEventos.Models;

public class Evento
{
    public string NomeEvento { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public int QntParticipantes { get; set; }
    public string Local { get; set; }
    public decimal CustoPorParticipante { get; set; }

    // Calcula a duração usando TimeSpan
    public TimeSpan Duracao => DataTermino - DataInicio;

    // Exibe a duração em dias de forma legível
    public int DuracaoEmDias => (int)Duracao.TotalDays;

    // Custo total baseado no número de participantes
    public decimal CustoTotal => QntParticipantes * CustoPorParticipante;
}
