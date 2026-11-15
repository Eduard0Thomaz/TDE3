using SQLite;

namespace SQLApp.Models;

// Cada classe = uma tabela do Modelo Lógico.

public class Cliente
{
    [PrimaryKey, AutoIncrement] public int CodigoCliente { get; set; }
    [MaxLength(50)] public string Nome { get; set; } = "";
    public long RG { get; set; }                      // long porque 10 dígitos estouram o int
    [MaxLength(14)] public string Telefone { get; set; } = "";

    [Ignore] public string Resumo => $"#{CodigoCliente} - {Nome} - RG {RG} - {Telefone}";
}

public class Produto
{
    [PrimaryKey, AutoIncrement] public int CodigoProduto { get; set; }
    [MaxLength(50)] public string NomeProduto { get; set; } = "";
    [MaxLength(50)] public string Tipo { get; set; } = "";
    public decimal Preco { get; set; }
    public int QtdEstoque { get; set; }

    [Ignore] public string Resumo => $"#{CodigoProduto} - {NomeProduto} ({Tipo}) - R$ {Preco:F2} - Estoque: {QtdEstoque}";
}

public class Compra
{
    [PrimaryKey, AutoIncrement] public int CodigoCompra { get; set; }
    public DateTime DataCompra { get; set; }
    public decimal ValorTotal { get; set; }
    public int CodigoCliente { get; set; }            // chave estrangeira -> Cliente

    [Ignore] public string Resumo { get; set; } = "";
}

public class ItemCompra
{
    [PrimaryKey, AutoIncrement] public int CodigoItem { get; set; }
    public int CodigoProduto { get; set; }            // chave estrangeira -> Produto
    public int CodigoCompra { get; set; }             // chave estrangeira -> Compra
    public int Quantidade { get; set; }
    public decimal ValorParcial { get; set; }

    [Ignore] public string Resumo { get; set; } = "";
}
