using SQLApp.Data;
using SQLApp.Models;

namespace SQLApp;

public partial class ClientesPage : ContentPage
{
    readonly Banco _db = Banco.Instancia;
    Cliente? _atual;   // cliente selecionado (null = cadastrando um novo)

    public ClientesPage() { InitializeComponent(); }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    async Task Carregar() => lstClientes.ItemsSource = await _db.Listar<Cliente>();

    void Limpar()
    {
        _atual = null;
        entNome.Text = entRg.Text = entTel.Text = "";
        lstClientes.SelectedItem = null;
    }

    void OnLimpar(object s, EventArgs e) => Limpar();

    void OnSelecionou(object s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Cliente c) return;
        _atual = c;
        entNome.Text = c.Nome;
        entRg.Text = c.RG.ToString();
        entTel.Text = c.Telefone;
    }

    async void OnSalvar(object s, EventArgs e)
    {
        var erro = Validador.Cliente(entNome.Text, entRg.Text, entTel.Text);
        if (erro != null) { await DisplayAlert("Atenção", erro, "OK"); return; }

        var c = _atual ?? new Cliente();
        c.Nome = entNome.Text.Trim();
        c.RG = long.Parse(entRg.Text.Trim());
        c.Telefone = entTel.Text.Trim();

        if (_atual == null) await _db.Inserir(c);   // Create
        else await _db.Atualizar(c);                // Update

        Limpar();
        await Carregar();
    }

    async void OnExcluir(object s, EventArgs e)
    {
        if (_atual == null) { await DisplayAlert("Atenção", "Selecione um cliente.", "OK"); return; }

        // Integridade: não exclui cliente que já tem compras
        var compras = await _db.Buscar<Compra>(c => c.CodigoCliente == _atual.CodigoCliente);
        if (compras.Count > 0) { await DisplayAlert("Atenção", "Este cliente possui compras e não pode ser excluído.", "OK"); return; }

        if (!await DisplayAlert("Confirmar", $"Excluir {_atual.Nome}?", "Sim", "Não")) return;
        await _db.Excluir(_atual);                  // Delete
        Limpar();
        await Carregar();
    }
}
