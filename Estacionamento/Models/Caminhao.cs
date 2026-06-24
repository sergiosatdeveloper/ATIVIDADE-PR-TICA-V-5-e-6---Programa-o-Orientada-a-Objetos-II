using Estacionamento.Enums;

namespace Estacionamento.Models;

public class Caminhao : Veiculo
{
    public Caminhao(string placa, string modelo, string cor)
        : base(placa, modelo, cor, TipoVeiculo.Caminhao)
    {
    }

    // Caminhão: R$ 18 com taxa de carga.
    // Como o enunciado não define percentual/valor, adotamos taxa percentual parametrizada:
    // 20% (0.20). Pode ser ajustado facilmente.
    public override decimal ValorHora => 18m;
    public override decimal TaxaAdicionalPercentual => 0.20m;
}

