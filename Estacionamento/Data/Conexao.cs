using System.Data;
using Microsoft.Data.SqlClient;

namespace Estacionamento.Data;

internal static class Conexao
{
    // Ajuste se necessário.
    // Prioridade:
    // 1) variável de ambiente ESTACIONAMENTO_CONN
    // 2) fallback para desenvolvimento local
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ESTACIONAMENTO_CONN")
        ?? "Server=SERGIO\\SQLEXPRESS;Database=EstacionamentoDb;Trusted_Connection=True;TrustServerCertificate=True";




    public static SqlConnection CriarConexao()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();

        // Diagnóstico: em qual banco e quais tabelas existem
        cmd.CommandText = "SELECT DB_NAME() AS DbName;";
        var dbName = cmd.ExecuteScalar()?.ToString();
        Console.WriteLine($"[DB] Conectado em: {dbName}");

        cmd.CommandText = "SELECT OBJECT_ID('dbo.Veiculos', 'U') AS ObjId;";
        var objId = cmd.ExecuteScalar();

        if (objId == null || objId == DBNull.Value)
        {
            Console.WriteLine("ERRO DB: dbo.Veiculos não existe na base conectada.");
            Console.WriteLine("Execute o schema 01_schema.sql no mesmo SQL Server/DB desta conexão.");
        }


        return conn;
    }

    public static void ValidarConexao()
    {
        using var conn = new SqlConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1";
        cmd.CommandType = CommandType.Text;
        cmd.ExecuteScalar();
    }
}

