using System.Data;
using Estacionamento.Data;
using Estacionamento.Enums;
using Estacionamento.Models;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Repositories;

public class TicketRepository
{
    public int CriarTicketEntrada(int veiculoId, int vaga)
    {
        using var conn = Conexao.CriarConexao();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
INSERT INTO dbo.Tickets (VeiculoId, Vaga, HorarioEntrada, Status)
OUTPUT INSERTED.Id
VALUES (@VeiculoId, @Vaga, SYSUTCDATETIME(), 1);
";

        cmd.Parameters.Add(new SqlParameter("@VeiculoId", SqlDbType.Int) { Value = veiculoId });
        cmd.Parameters.Add(new SqlParameter("@Vaga", SqlDbType.Int) { Value = vaga });

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public Ticket? ObterTicket(int ticketId)
    {
        using var conn = Conexao.CriarConexao();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
SELECT t.Id, t.VeiculoId, t.Vaga, t.HorarioEntrada, t.HorarioSaida, t.Status, t.ValorTotal,
       v.Placa
FROM dbo.Tickets t
JOIN dbo.Veiculos v ON v.Id = t.VeiculoId
WHERE t.Id = @Id;
";

        cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = ticketId });

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new Ticket
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            VeiculoId = reader.GetInt32(reader.GetOrdinal("VeiculoId")),
            Vaga = reader.GetInt32(reader.GetOrdinal("Vaga")),
            HorarioEntrada = reader.GetDateTime(reader.GetOrdinal("HorarioEntrada")),
            HorarioSaida = reader.IsDBNull(reader.GetOrdinal("HorarioSaida")) ? null : reader.GetDateTime(reader.GetOrdinal("HorarioSaida")),
            Status = reader.GetInt32(reader.GetOrdinal("Status")) switch
            {
                1 => "Ativo",
                2 => "Encerrado",
                3 => "Pago",
                _ => "Ativo"
            },
            ValorTotal = reader.IsDBNull(reader.GetOrdinal("ValorTotal")) ? null : reader.GetDecimal(reader.GetOrdinal("ValorTotal")),
            Placa = reader.GetString(reader.GetOrdinal("Placa"))
        };
    }

    public TicketResultado EncerrarTicketECalcularValor(int ticketId)
    {
        using var conn = Conexao.CriarConexao();
        using var tx = conn.BeginTransaction();

        try
        {
            // 1) Ler ticket/veículo
            int statusInt;
            int veiculoTipoInt;
            string placa;
            string modelo;
            string cor;
            DateTime horarioEntrada;

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
SELECT t.Id, t.VeiculoId, t.Vaga, t.HorarioEntrada, t.Status,
       v.Placa, v.Modelo, v.Cor, v.Tipo
FROM dbo.Tickets t
JOIN dbo.Veiculos v ON v.Id = t.VeiculoId
WHERE t.Id = @Id;
";

                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = ticketId });

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    throw new Exception("Ticket não encontrado.");

                statusInt = reader.GetInt32(reader.GetOrdinal("Status"));
                if (statusInt != 1)
                    throw new Exception("Somente tickets Ativo podem ser encerrados.");

                veiculoTipoInt = reader.GetInt32(reader.GetOrdinal("Tipo"));
                placa = reader.GetString(reader.GetOrdinal("Placa"));
                modelo = reader.GetString(reader.GetOrdinal("Modelo"));
                cor = reader.GetString(reader.GetOrdinal("Cor"));
                horarioEntrada = reader.GetDateTime(reader.GetOrdinal("HorarioEntrada"));
            }

            // 2) Calcular valor
            var tipo = (TipoVeiculo)veiculoTipoInt;
            Veiculo veiculo = tipo switch
            {
                TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                _ => throw new Exception("Tipo de veículo não suportado.")
            };

            var horarioSaida = DateTime.UtcNow;
            var minutos = (int)Math.Ceiling((horarioSaida - horarioEntrada).TotalMinutes);

            int horasCobradas;
            if (minutos <= 15)
            {
                horasCobradas = 1;
            }
            else
            {
                var horasInteiras = minutos / 60;
                var resto = minutos % 60;
                horasCobradas = resto > 30 ? horasInteiras + 1 : horasInteiras;
                if (horasCobradas <= 0) horasCobradas = 1;
            }

            var valorTotal = veiculo.CalcularValorHorasCobradas(horasCobradas);
            var horasDecimal = minutos / 60.0;

            // 3) Atualizar ticket (reader já fechou)
            using (var update = conn.CreateCommand())
            {
                update.Transaction = tx;
                update.CommandText = @"
UPDATE dbo.Tickets
SET HorarioSaida = @Saida,
    Status = 2,
    ValorTotal = @ValorTotal
WHERE Id = @Id;
";

                update.Parameters.Add(new SqlParameter("@Saida", SqlDbType.DateTime2) { Value = horarioSaida });
                update.Parameters.Add(new SqlParameter("@ValorTotal", SqlDbType.Decimal) { Value = valorTotal });
                update.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = ticketId });

                update.ExecuteNonQuery();
            }

            tx.Commit();
            return new TicketResultado(ticketId, minutos, horasCobradas, horasDecimal, valorTotal);
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void RegistrarPagamento(int ticketId, TipoPagamento tipoPagamento, decimal valor)
    {
        using var conn = Conexao.CriarConexao();
        using var tx = conn.BeginTransaction();

        try
        {
            var ticket = ObterTicket(ticketId);
            if (ticket is null) throw new Exception("Ticket não encontrado.");
            if (ticket.Status != "Encerrado")
                throw new Exception("Pagamento só pode ser feito após encerrar (Status=Encerrado)." );
            if (ticket.ValorTotal is null) throw new Exception("Ticket sem valor total.");

            if (valor <= 0) throw new Exception("Valor de pagamento inválido.");
            if (valor != ticket.ValorTotal.Value)
                throw new Exception($"Valor incorreto. Esperado: {ticket.ValorTotal.Value:C2}.");

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO dbo.Pagamentos (TicketId, Tipo, Valor, DataHora)
VALUES (@TicketId, @Tipo, @Valor, SYSUTCDATETIME());
";

                cmd.Parameters.Add(new SqlParameter("@TicketId", SqlDbType.Int) { Value = ticketId });
                cmd.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.Int)
                {
                    Value = tipoPagamento == TipoPagamento.Dinheiro ? 1 : 2
                });
                cmd.Parameters.Add(new SqlParameter("@Valor", SqlDbType.Decimal) { Value = valor });
                cmd.ExecuteNonQuery();
            }

            using (var update = conn.CreateCommand())
            {
                update.Transaction = tx;
                update.CommandText = @"
UPDATE dbo.Tickets
SET Status = 3
WHERE Id = @Id;
";

                update.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = ticketId });
                update.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Ticket> ListarTickets()
    {
        using var conn = Conexao.CriarConexao();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
SELECT t.Id, t.VeiculoId, t.Vaga, t.HorarioEntrada, t.HorarioSaida, t.Status, t.ValorTotal,
       v.Placa
FROM dbo.Tickets t
JOIN dbo.Veiculos v ON v.Id = t.VeiculoId
ORDER BY t.Id DESC;
";

        using var reader = cmd.ExecuteReader();
        var list = new List<Ticket>();

        while (reader.Read())
        {
            list.Add(new Ticket
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                VeiculoId = reader.GetInt32(reader.GetOrdinal("VeiculoId")),
                Vaga = reader.GetInt32(reader.GetOrdinal("Vaga")),
                HorarioEntrada = reader.GetDateTime(reader.GetOrdinal("HorarioEntrada")),
                HorarioSaida = reader.IsDBNull(reader.GetOrdinal("HorarioSaida")) ? null : reader.GetDateTime(reader.GetOrdinal("HorarioSaida")),
                Status = reader.GetInt32(reader.GetOrdinal("Status")) switch
                {
                    1 => "Ativo",
                    2 => "Encerrado",
                    3 => "Pago",
                    _ => "Ativo"
                },
                ValorTotal = reader.IsDBNull(reader.GetOrdinal("ValorTotal")) ? null : reader.GetDecimal(reader.GetOrdinal("ValorTotal")),
                Placa = reader.GetString(reader.GetOrdinal("Placa"))
            });
        }

        return list;
    }
}

public record TicketResultado(int TicketId, int TempoTotalMinutos, int HorasCobradas, double HorasCobradasDecimal, decimal ValorTotal);

