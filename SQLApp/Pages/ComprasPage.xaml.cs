using SQLApp.Data;
using SQLApp.Models;

namespace SQLApp;

public partial class ComprasPage : ContentPage
{
    readonly Banco _db = Banco.Instancia;
    List<Cliente> _clientes = new();
    List<Produto> _produtos = new();
    Compra? _compra;       // compra selecionada (null = nova)
    ItemCompra? _item;     // item selecionado (null = novo)
    DateTime DataEscolhida => dpData.Date ?? DateTime.Today;

    public ComprasPage() { InitializeComponent(); }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    // Recarrega clientes, produtos, compras e (se houver compra selecionada) os itens
    async Task Carregar()
    {
        _clientes = await _db.Listar<Cliente>();
        _produtos = await _db.Listar<Produto>();
        pckCliente.ItemsSource = _clientes;
        pckProduto.ItemsSource = _produtos;

        var compras = await _db.Listar<Compra>();
        foreach (var c in compras)
        {
            var cli = _clientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
            c.Resumo = $"#{c.CodigoCompra} - {cli?.Nome} - {c.DataCompra:dd/MM/yyyy} - R$ {c.ValorTotal:F2}";
        }
        lstCompras.ItemsSource = compras;

        // mantém a referência da compra atual atualizada
        _compra = compras.FirstOrDefault(c => c.CodigoCompra == _compra?.CodigoCompra);
        areaItens.IsVisible = _compra != null;
        if (_compra != null)
        {
            pckCliente.SelectedItem = _clientes.FirstOrDefault(c => c.CodigoCliente == _compra.CodigoCliente);
            await CarregarItens();
        }
    }

    async Task CarregarItens()
    {
        var itens = await _db.Buscar<ItemCompra>(i => i.CodigoCompra == _compra!.CodigoCompra);
        foreach (var i in itens)
        {
            var p = _produtos.FirstOrDefault(x => x.CodigoProduto == i.CodigoProduto);
            i.Resumo = $"{p?.NomeProduto} x{i.Quantidade} = R$ {i.ValorParcial:F2}";
        }
        lstItens.ItemsSource = itens;
        lblTotal.Text = $"Valor total: R$ {_compra!.ValorTotal:F2}";
        _item = null;
    }

    // Soma os itens e grava em Compra.ValorTotal
    async Task RecalcularTotal()
    {
        var itens = await _db.Buscar<ItemCompra>(i => i.CodigoCompra == _compra!.CodigoCompra);
        _compra!.ValorTotal = itens.Sum(i => i.ValorParcial);
        await _db.Atualizar(_compra);
    }

    // ================= COMPRA =================

    void OnNovaCompra(object s, EventArgs e)
    {
        _compra = null; _item = null;
        pckCliente.SelectedItem = null;
        dpData.Date = DateTime.Today;
        areaItens.IsVisible = false;
        lstCompras.SelectedItem = null;
    }

    async void OnSelecionouCompra(object s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Compra c) return;
        _compra = c;
        pckCliente.SelectedItem = _clientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
        dpData.Date = c.DataCompra;
        areaItens.IsVisible = true;
        LimparItemCampos();
        await CarregarItens();
    }

    async void OnSalvarCompra(object s, EventArgs e)
    {
        var cliente = pckCliente.SelectedItem as Cliente;
        var erro = Validador.Compra(cliente, DataEscolhida);
        if (erro != null) { await DisplayAlert("Atenção", erro, "OK"); return; }

        if (_compra == null)
        {
            _compra = new Compra { CodigoCliente = cliente!.CodigoCliente, DataCompra = DataEscolhida, ValorTotal = 0 };
            await _db.Inserir(_compra);
        }
        else
        {
            _compra.CodigoCliente = cliente!.CodigoCliente;
            _compra.DataCompra = DataEscolhida;
            await _db.Atualizar(_compra);
        }
        await Carregar();
    }

    async void OnExcluirCompra(object s, EventArgs e)
    {
        if (_compra == null) { await DisplayAlert("Atenção", "Selecione uma compra.", "OK"); return; }
        if (!await DisplayAlert("Confirmar", "Excluir a compra e todos os seus itens?", "Sim", "Não")) return;

        // devolve ao estoque tudo o que estava na compra e apaga os itens
        var itens = await _db.Buscar<ItemCompra>(i => i.CodigoCompra == _compra.CodigoCompra);
        foreach (var i in itens)
        {
            var p = _produtos.FirstOrDefault(x => x.CodigoProduto == i.CodigoProduto);
            if (p != null) { p.QtdEstoque += i.Quantidade; await _db.Atualizar(p); }
            await _db.Excluir(i);
        }
        await _db.Excluir(_compra);
        OnNovaCompra(s, e);
        await Carregar();
    }

    // ================= ITENS =================

    void LimparItemCampos()
    {
        _item = null;
        pckProduto.SelectedItem = null;
        entQtd.Text = "";
    }

    void OnLimparItem(object s, EventArgs e) { LimparItemCampos(); lstItens.SelectedItem = null; }

    void OnSelecionouItem(object s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ItemCompra i) return;
        _item = i;
        pckProduto.SelectedItem = _produtos.FirstOrDefault(p => p.CodigoProduto == i.CodigoProduto);
        entQtd.Text = i.Quantidade.ToString();
    }

    async void OnSalvarItem(object s, EventArgs e)
    {
        if (_compra == null) return;

        // Ao editar, o produto é o do próprio item (só a quantidade muda)
        var produto = _item != null
            ? _produtos.First(p => p.CodigoProduto == _item.CodigoProduto)
            : pckProduto.SelectedItem as Produto;

        var erro = Validador.Item(produto, entQtd.Text);
        if (erro != null) { await DisplayAlert("Atenção", erro, "OK"); return; }
        int qtd = int.Parse(entQtd.Text);

        if (_item == null)
        {
            // NOVO ITEM
            if (qtd > produto!.QtdEstoque)
            { await DisplayAlert("Atenção", $"Estoque insuficiente (disponível: {produto.QtdEstoque}).", "OK"); return; }

            produto.QtdEstoque -= qtd;
            await _db.Atualizar(produto);
            await _db.Inserir(new ItemCompra
            {
                CodigoCompra = _compra.CodigoCompra,
                CodigoProduto = produto.CodigoProduto,
                Quantidade = qtd,
                ValorParcial = produto.Preco * qtd
            });
        }
        else
        {
            // EDITAR ITEM: só ajusta a diferença de quantidade no estoque
            int diferenca = qtd - _item.Quantidade;
            if (diferenca > produto!.QtdEstoque)
            { await DisplayAlert("Atenção", $"Estoque insuficiente (disponível: {produto.QtdEstoque}).", "OK"); return; }

            produto.QtdEstoque -= diferenca;
            await _db.Atualizar(produto);
            _item.Quantidade = qtd;
            _item.ValorParcial = produto.Preco * qtd;
            await _db.Atualizar(_item);
        }

        await RecalcularTotal();
        LimparItemCampos();
        await Carregar();
    }

    async void OnExcluirItem(object s, EventArgs e)
    {
        if (_item == null) { await DisplayAlert("Atenção", "Selecione um item.", "OK"); return; }
        if (!await DisplayAlert("Confirmar", "Excluir este item?", "Sim", "Não")) return;

        var produto = _produtos.FirstOrDefault(p => p.CodigoProduto == _item.CodigoProduto);
        if (produto != null) { produto.QtdEstoque += _item.Quantidade; await _db.Atualizar(produto); }

        await _db.Excluir(_item);
        await RecalcularTotal();
        LimparItemCampos();
        await Carregar();
    }
}
