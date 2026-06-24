using Estacionamento.Enums;

namespace Estacionamento.Models;

public class Carro : Veiculo
{
    public Carro(string placa, string modelo, string cor)
        : base(placa, modelo, cor, TipoVeiculo.Carro)
    {
    }

    // Carro: R$ 10 sem taxa adicional
    public override decimal ValorHora => 10m;
    public override decimal TaxaAdicionalPercentual => 0m;
}

