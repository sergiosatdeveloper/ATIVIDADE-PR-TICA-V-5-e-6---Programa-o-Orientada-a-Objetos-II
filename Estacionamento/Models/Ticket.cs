namespace Estacionamento.Models;

public class Ticket
{
    public int Id { get; set; }
    public int VeiculoId { get; set; }
    public int Vaga { get; set; }

    public DateTime HorarioEntrada { get; set; }
    public DateTime? HorarioSaida { get; set; }

    public string Status { get; set; } = "Ativo"; // Ativo | Encerrado | Pago

    public decimal? ValorTotal { get; set; }

    // Campo auxiliar para retorno no console
    public int HorasCobradas { get; set; }
    public double HorasCobradasDecimal { get; set; }

    public string Placa { get; set; } = "";
}

