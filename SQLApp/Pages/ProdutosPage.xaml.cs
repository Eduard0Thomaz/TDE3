using System.Globalization;
using SQLApp.Data;
using SQLApp.Models;

namespace SQLApp;

public partial class ProdutosPage : ContentPage
{
    readonly Banco _db = Banco.Instancia;
    Produto? _atual;

    public ProdutosPage() { InitializeComponent(); }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    async Task Carregar() => lstProdutos.ItemsSource = await _db.Listar<Produto>();

    void Limpar()
    {
        _atual = null;
        entNome.Text = entTipo.Text = entPreco.Text = entEstoque.Text = "";
        lstProdutos.SelectedItem = null;
    }

    void OnLimpar(object s, EventArgs e) => Limpar();

    void OnSelecionou(object s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Produto p) return;
        _atual = p;
        entNome.Text = p.NomeProduto;
        entTipo.Text = p.Tipo;
        entPreco.Text = p.Preco.ToString("F2", CultureInfo.InvariantCulture);
        entEstoque.Text = p.QtdEstoque.ToString();
    }

    async void OnSalvar(object s, EventArgs e)
    {
        var erro = Validador.Produto(entNome.Text, entTipo.Text, entPreco.Text, entEstoque.Text);
        if (erro != null) { await DisplayAlert("Atenção", erro, "OK"); return; }

        Validador.TentaPreco(entPreco.Text, out var preco);
        var p = _atual ?? new Produto();
        p.NomeProduto = entNome.Text.Trim();
        p.Tipo = entTipo.Text.Trim();
        p.Preco = preco;
        p.QtdEstoque = int.Parse(entEstoque.Text);

        if (_atual == null) await _db.Inserir(p);
        else await _db.Atualizar(p);

        Limpar();
        await Carregar();
    }

    async void OnExcluir(object s, EventArgs e)
    {
        if (_atual == null) { await DisplayAlert("Atenção", "Selecione um produto.", "OK"); return; }

        var itens = await _db.Buscar<ItemCompra>(i => i.CodigoProduto == _atual.CodigoProduto);
        if (itens.Count > 0) { await DisplayAlert("Atenção", "Este produto está em compras e não pode ser excluído.", "OK"); return; }

        if (!await DisplayAlert("Confirmar", $"Excluir {_atual.NomeProduto}?", "Sim", "Não")) return;
        await _db.Excluir(_atual);
        Limpar();
        await Carregar();
    }
}
