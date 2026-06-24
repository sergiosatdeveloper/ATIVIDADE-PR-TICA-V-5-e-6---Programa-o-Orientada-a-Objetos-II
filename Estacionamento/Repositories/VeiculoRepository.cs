using System.Data;
using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories;

public class VeiculoRepository
{
    public int Criar(Veiculo veiculo)
    {
        using var conn = Conexao.CriarConexao();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
INSERT INTO dbo.Veiculos (Placa, Modelo, Cor, Tipo)
OUTPUT INSERTED.Id
VALUES (@Placa, @Modelo, @Cor, @Tipo);
";

        cmd.Parameters.Add(new SqlParameter("@Placa", SqlDbType.NVarChar, 15) { Value = veiculo.Placa });
        cmd.Parameters.Add(new SqlParameter("@Modelo", SqlDbType.NVarChar, 60) { Value = veiculo.Modelo });
        cmd.Parameters.Add(new SqlParameter("@Cor", SqlDbType.NVarChar, 30) { Value = veiculo.Cor });
        // Tipo no banco é INT
        cmd.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.Int) { Value = (int)veiculo.Tipo });


        var result = cmd.ExecuteScalar();
        if (result == null || result == DBNull.Value)
            throw new Exception("Falha ao inserir veículo: OUTPUT INSERTED.Id retornou vazio.");

        var id = Convert.ToInt32(result);
        if (id <= 0)
            throw new Exception($"Falha ao inserir veículo: OUTPUT INSERTED.Id retornou {id} (esperado > 0).");

        return id;
    }

    public Veiculo? ObterPorPlaca(string placa)
    {
        using var conn = Conexao.CriarConexao();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
SELECT Id, Placa, Modelo, Cor, Tipo
FROM dbo.Veiculos
WHERE Placa = @Placa;
";

        cmd.Parameters.Add(new SqlParameter("@Placa", SqlDbType.NVarChar, 15) { Value = placa });

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        var modelo = reader.GetString(reader.GetOrdinal("Modelo"));
        var cor = reader.GetString(reader.GetOrdinal("Cor"));
        // Tipo no banco é INT
        var tipoInt = reader.GetInt32(reader.GetOrdinal("Tipo"));

        if (!Enum.IsDefined(typeof(TipoVeiculo), tipoInt))
            throw new Exception($"Tipo de veículo inválido no banco: {tipoInt}");

        var tipo = (TipoVeiculo)tipoInt;

        var id = reader.GetInt32(reader.GetOrdinal("Id"));

        Veiculo? veiculo = tipo switch
        {
            TipoVeiculo.Carro => new Carro(placa, modelo, cor),
            TipoVeiculo.Moto => new Moto(placa, modelo, cor),
            TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
            _ => throw new Exception("Tipo de veículo não suportado.")
        };

        if (veiculo is null) throw new Exception("Falha ao instanciar veículo.");

        veiculo.Id = id;
        return veiculo;

    }
}

