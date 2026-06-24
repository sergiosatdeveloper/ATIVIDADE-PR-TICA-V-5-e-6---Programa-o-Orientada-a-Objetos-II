using Estacionamento.Enums;

namespace Estacionamento.Models;

public abstract class Veiculo
{
    protected Veiculo(string placa, string modelo, string cor, TipoVeiculo tipo)
    {
        Placa = placa;
        Modelo = modelo;
        Cor = cor;
        Tipo = tipo;
    }

    public int Id { get; set; }

    public string Placa { get; }
    public string Modelo { get; }
    public string Cor { get; }
    public TipoVeiculo Tipo { get; }


    // Valor base por hora
    public abstract decimal ValorHora { get; }

    // Taxa adicional específica do tipo (por regra definida)
    public abstract decimal TaxaAdicionalPercentual { get; }

    public decimal CalcularValorHorasCobradas(int horasCobradas)
    {
        var subtotal = horasCobradas * ValorHora;
        var adicional = subtotal * TaxaAdicionalPercentual;
        return subtotal + adicional;
    }

    public override string ToString() => $"{Placa} - {Modelo} ({Cor}) [{Tipo}]";
}

