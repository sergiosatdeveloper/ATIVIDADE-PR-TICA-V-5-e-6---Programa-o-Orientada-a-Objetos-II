using System;
using System.Linq;
using System.Windows.Forms;
using Estacionamento.Enums;
using Estacionamento.Models;
using Estacionamento.Repositories;

namespace Estacionamento;

public partial class Form1 : Form
{
    private readonly VeiculoRepository _veiculoRepository = new();
    private readonly TicketRepository _ticketRepository = new();

    // Cadastro de veículo
    private TextBox txtPlaca;
    private TextBox txtModelo;
    private TextBox txtCor;
    private ComboBox cmbTipo;
    private Button btnCadastrar;

    // Entrada
    private TextBox txtPlacaEntrada;
    private NumericUpDown nudVagaEntrada;
    private Button btnEntrada;

    // Saída
    private NumericUpDown nudTicketSaida;
    private Button btnSaida;

    // Pagamento
    private NumericUpDown nudTicketPagamento;
    private ComboBox cmbPagamento;
    private NumericUpDown nudValorPagamento;
    private Button btnPagamento;

    // Listar
    private Button btnListar;
    private ListBox lstTickets;

    private readonly Label lblStatus;

    public Form1()
    {
        Text = "Estacionamento - POO II (WinForms)";
        Width = 1050;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;

        lblStatus = new Label { Left = 20, Top = 560, Width = 980, Height = 30, Text = "" };
        Controls.Add(lblStatus);

        BuildCadastro();
        BuildEntrada();
        BuildSaida();
        BuildPagamento();
        BuildListar();
    }

    private void BuildCadastro()
    {
        var group = new GroupBox { Left = 20, Top = 20, Width = 980, Height = 120, Text = "1) Cadastrar veículo" };
        Controls.Add(group);

        group.Controls.Add(new Label { Left = 15, Top = 30, Width = 60, Text = "Placa" });
        txtPlaca = new TextBox { Left = 70, Top = 25, Width = 190 };
        group.Controls.Add(txtPlaca);

        group.Controls.Add(new Label { Left = 200, Top = 30, Width = 70, Text = "Modelo" });
        txtModelo = new TextBox { Left = 275, Top = 25, Width = 220 };
        group.Controls.Add(txtModelo);

        group.Controls.Add(new Label { Left = 520, Top = 30, Width = 40, Text = "Cor" });
        txtCor = new TextBox { Left = 565, Top = 25, Width = 120 };
        group.Controls.Add(txtCor);

        group.Controls.Add(new Label { Left = 700, Top = 30, Width = 60, Text = "Tipo" });
        cmbTipo = new ComboBox { Left = 760, Top = 25, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbTipo.Items.AddRange(new[] { "Carro", "Moto", "Caminhão" });
        cmbTipo.SelectedIndex = 0;
        group.Controls.Add(cmbTipo);

        btnCadastrar = new Button { Left = 840, Top = 70, Width = 80, Text = "Salvar" };
        btnCadastrar.Click += (_, __) => CadastrarVeiculo();
        group.Controls.Add(btnCadastrar);
    }

    private void BuildEntrada()
    {
        var group = new GroupBox { Left = 20, Top = 150, Width = 980, Height = 100, Text = "2) Entrada (gera ticket)" };
        Controls.Add(group);

        group.Controls.Add(new Label { Left = 15, Top = 35, Width = 120, Text = "Placa do veículo" });
        txtPlacaEntrada = new TextBox { Left = 140, Top = 30, Width = 140 };
        group.Controls.Add(txtPlacaEntrada);

        group.Controls.Add(new Label { Left = 300, Top = 35, Width = 80, Text = "Vaga" });
        nudVagaEntrada = new NumericUpDown { Left = 380, Top = 30, Width = 80, Minimum = 1, Maximum = 9999, Value = 1 };
        group.Controls.Add(nudVagaEntrada);

        btnEntrada = new Button { Left = 480, Top = 26, Width = 160, Text = "Gerar Ticket" };
        btnEntrada.Click += (_, __) => Entrada();
        group.Controls.Add(btnEntrada);
    }

    private void BuildSaida()
    {
        var group = new GroupBox { Left = 20, Top = 260, Width = 480, Height = 120, Text = "3) Saída (calcular valor)" };
        Controls.Add(group);

        group.Controls.Add(new Label { Left = 15, Top = 40, Width = 120, Text = "Id do ticket" });
        nudTicketSaida = new NumericUpDown { Left = 140, Top = 35, Width = 120, Minimum = 1, Maximum = 999999, Value = 1 };
        group.Controls.Add(nudTicketSaida);

        btnSaida = new Button { Left = 15, Top = 70, Width = 245, Text = "Encerrar e Calcular" };
        btnSaida.Click += (_, __) => Saida();
        group.Controls.Add(btnSaida);
    }

    private void BuildPagamento()
    {
        var group = new GroupBox { Left = 520, Top = 260, Width = 480, Height = 120, Text = "4) Pagamento" };
        Controls.Add(group);

        group.Controls.Add(new Label { Left = 15, Top = 20, Width = 120, Text = "Id do ticket" });
        nudTicketPagamento = new NumericUpDown { Left = 140, Top = 15, Width = 120, Minimum = 1, Maximum = 999999, Value = 1 };
        group.Controls.Add(nudTicketPagamento);

        group.Controls.Add(new Label { Left = 270, Top = 20, Width = 90, Text = "Tipo" });
        cmbPagamento = new ComboBox { Left = 360, Top = 15, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbPagamento.Items.AddRange(new[] { "Dinheiro", "Cartão" });
        cmbPagamento.SelectedIndex = 0;
        group.Controls.Add(cmbPagamento);

        group.Controls.Add(new Label { Left = 15, Top = 50, Width = 130, Text = "Valor" });
        nudValorPagamento = new NumericUpDown { Left = 140, Top = 45, Width = 150, Minimum = 0, Maximum = 9999999, DecimalPlaces = 2, Value = 0 };
        group.Controls.Add(nudValorPagamento);

        btnPagamento = new Button { Left = 15, Top = 75, Width = 445, Text = "Registrar Pagamento" };
        btnPagamento.Click += (_, __) => Pagamento();
        group.Controls.Add(btnPagamento);
    }

    private void BuildListar()
    {
        var group = new GroupBox { Left = 20, Top = 390, Width = 980, Height = 160, Text = "5) Listar tickets" };
        Controls.Add(group);

        btnListar = new Button { Left = 15, Top = 20, Width = 120, Text = "Listar" };
        btnListar.Click += (_, __) => ListarTickets();
        group.Controls.Add(btnListar);

        lstTickets = new ListBox { Left = 15, Top = 50, Width = 950, Height = 95 };
        group.Controls.Add(lstTickets);
    }

    private void CadastrarVeiculo()
    {
        try
        {
            var placa = txtPlaca.Text?.Trim();
            if (string.IsNullOrWhiteSpace(placa) || placa.Length < 5) throw new Exception("Placa inválida.");

            var modelo = txtModelo.Text?.Trim();
            if (string.IsNullOrWhiteSpace(modelo)) throw new Exception("Modelo obrigatório.");

            var cor = txtCor.Text?.Trim();
            if (string.IsNullOrWhiteSpace(cor)) throw new Exception("Cor obrigatória.");

            TipoVeiculo tipo = cmbTipo.SelectedIndex switch
            {
                0 => TipoVeiculo.Carro,
                1 => TipoVeiculo.Moto,
                2 => TipoVeiculo.Caminhao,
                _ => throw new Exception("Tipo inválido.")
            };

            Veiculo veiculo = tipo switch
            {
                TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                _ => throw new Exception("Tipo inválido.")
            };

            var id = _veiculoRepository.Criar(veiculo);
            lblStatus.Text = $"Veículo cadastrado com Id={id}.";

            txtPlaca.Clear();
            txtModelo.Clear();
            txtCor.Clear();
            txtPlaca.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            lblStatus.Text = "Erro: " + ex.Message;
        }
    }

    private void Entrada()
    {
        try
        {
            var placa = txtPlacaEntrada.Text?.Trim();
            if (string.IsNullOrWhiteSpace(placa)) throw new Exception("Placa obrigatória.");

            var veiculo = _veiculoRepository.ObterPorPlaca(placa) ?? throw new Exception("Veículo não cadastrado. Cadastre antes.");

            var vaga = (int)nudVagaEntrada.Value;
            if (vaga <= 0) throw new Exception("Vaga inválida.");

            var ticketId = _ticketRepository.CriarTicketEntrada(veiculo.Id, vaga);

            lblStatus.Text = $"Ticket gerado: Id={ticketId}. Status=Ativo.";
            nudTicketSaida.Value = ticketId;
            nudTicketPagamento.Value = ticketId;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            lblStatus.Text = "Erro: " + ex.Message;
        }
    }

    private void Saida()
    {
        try
        {
            var ticketId = (int)nudTicketSaida.Value;
            if (ticketId <= 0) throw new Exception("Id inválido.");

            var resultado = _ticketRepository.EncerrarTicketECalcularValor(ticketId);
            lblStatus.Text = $"Saída registrada. Valor total={resultado.ValorTotal:C2} | Min={resultado.TempoTotalMinutos} | Horas={resultado.HorasCobradasDecimal:0.##}";

            nudTicketPagamento.Value = ticketId;
            nudValorPagamento.Value = decimal.Round(resultado.ValorTotal, 2);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            lblStatus.Text = "Erro: " + ex.Message;
        }
    }

    private void Pagamento()
    {
        try
        {
            var ticketId = (int)nudTicketPagamento.Value;
            if (ticketId <= 0) throw new Exception("Id inválido.");

            var tipoPagamento = cmbPagamento.SelectedIndex switch
            {
                0 => TipoPagamento.Dinheiro,
                1 => TipoPagamento.Cartao,
                _ => throw new Exception("Tipo de pagamento inválido.")
            };

            var valor = nudValorPagamento.Value;
            if (valor <= 0) throw new Exception("Valor inválido.");

            _ticketRepository.RegistrarPagamento(ticketId, tipoPagamento, valor);
            lblStatus.Text = "Pagamento registrado. Status do ticket atualizado para Pago.";

            ListarTickets();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            lblStatus.Text = "Erro: " + ex.Message;
        }
    }

    private void ListarTickets()
    {
        try
        {
            var tickets = _ticketRepository.ListarTickets();
            lstTickets.Items.Clear();

            foreach (var t in tickets.OrderByDescending(x => x.Id))
            {
                var saida = t.HorarioSaida is null ? "-" : t.HorarioSaida.Value.ToString("yyyy-MM-dd HH:mm");
                var valorTotal = t.ValorTotal is null ? "-" : t.ValorTotal.Value.ToString("C2");
                lstTickets.Items.Add($"Id={t.Id} | Placa={t.Placa} | Entrada={t.HorarioEntrada:yyyy-MM-dd HH:mm} | Saída={saida} | Vaga={t.Vaga} | Status={t.Status} | Valor={valorTotal}");
            }

            lblStatus.Text = $"Total: {tickets.Count}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            lblStatus.Text = "Erro: " + ex.Message;
        }
    }
}

