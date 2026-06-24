using Estacionamento.Enums;

namespace Estacionamento.Models;

public class Pagamento
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public TipoPagamento Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
}

