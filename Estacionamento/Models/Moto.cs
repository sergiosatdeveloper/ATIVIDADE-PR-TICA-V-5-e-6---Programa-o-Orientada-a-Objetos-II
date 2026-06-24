using Estacionamento.Enums;

namespace Estacionamento.Models;

public class Moto : Veiculo
{
    public Moto(string placa, string modelo, string cor)
        : base(placa, modelo, cor, TipoVeiculo.Moto)
    {
    }

    // Moto: R$ 5 sem taxa
    public override decimal ValorHora => 5m;
    public override decimal TaxaAdicionalPercentual => 0m;
}

