using System;
using System.Windows;
using System.Windows.Controls;
using SapaioDigital.App.Data;
using SapaioDigital.App.Models;
using SapaioDigital.App.Services;

namespace SapaioDigital.App.Views;

public partial class CadastroClienteRapidoWindow : Window
{
    private bool _atualizandoEndereco;
    public Cliente? ClienteCadastrado { get; private set; }

    public CadastroClienteRapidoWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TxtNome.Focus();
    }

    private async void TxtCep_TextChanged(object sender, TextChangedEventArgs e)
    {
        string digitos = CepService.LimparCep(TxtCep.Text);
        if (digitos.Length == 8)
            await ConsultarCepAsync(digitos);
    }

    private async void BtnBuscarCep_Click(object sender, RoutedEventArgs e)
    {
        string digitos = CepService.LimparCep(TxtCep.Text);
        if (digitos.Length != 8)
        {
            MessageBox.Show("Informe um CEP válido com 8 dígitos.", "CEP", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        await ConsultarCepAsync(digitos);
    }

    private async System.Threading.Tasks.Task ConsultarCepAsync(string cep)
    {
        try
        {
            BtnBuscarCep.IsEnabled = false;
            var res = await CepService.BuscarAsync(cep);
            if (!res.Sucesso)
            {
                MessageBox.Show(res.Erro, "CEP", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            _atualizandoEndereco = true;
            TxtRua.Text = res.Rua;
            TxtCidade.Text = res.Cidade;
            TxtUf.Text = res.Uf;
            _atualizandoEndereco = false;
            MontarEnderecoCompleto();
            TxtNumero.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao consultar CEP: {ex.Message}", "CEP", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            BtnBuscarCep.IsEnabled = true;
        }
    }

    private void CampoEndereco_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_atualizandoEndereco)
            MontarEnderecoCompleto();
    }

    private void MontarEnderecoCompleto()
    {
        string rua = TxtRua.Text.Trim();
        string num = TxtNumero.Text.Trim();
        string cid = TxtCidade.Text.Trim();
        string uf = TxtUf.Text.Trim().ToUpperInvariant();

        string parte1 = string.IsNullOrEmpty(num) ? rua : $"{rua}, {num}";
        string parte2 = string.IsNullOrEmpty(uf) ? cid : $"{cid}/{uf}";

        if (!string.IsNullOrEmpty(parte1) && !string.IsNullOrEmpty(parte2))
            TxtEndereco.Text = $"{parte1} - {parte2}";
        else
            TxtEndereco.Text = !string.IsNullOrEmpty(parte1) ? parte1 : parte2;
    }

    private void BtnSalvar_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNome.Text) || string.IsNullOrWhiteSpace(TxtTelefone.Text))
        {
            MessageBox.Show("Nome e Telefone / WhatsApp são obrigatórios.", "Validação", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var cliente = new Cliente
        {
            Nome = TxtNome.Text.Trim(),
            TelefoneWhatsApp = TxtTelefone.Text.Trim(),
            Endereco = TxtEndereco.Text.Trim()
        };

        DatabaseService.SalvarCliente(cliente);
        ClienteCadastrado = cliente;
        DialogResult = true;
        Close();
    }

    private void BtnCancelar_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
