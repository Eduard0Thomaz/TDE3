using System.Globalization;
using System.Text.RegularExpressions;
using SQLApp.Models;

namespace SQLApp.Data;

// Todas as validações ficam aqui. Cada método devolve:
//   null  -> dados válidos
//   texto -> mensagem de erro para mostrar ao usuário
public static class Validador
{
    public static string? Cliente(string? nome, string? rg, string? tel)
    {
        if (string.IsNullOrWhiteSpace(nome)) return "Informe o nome.";
        if (nome.Trim().Length > 50) return "O nome deve ter no máximo 50 caracteres.";
        if (string.IsNullOrWhiteSpace(rg) || !Regex.IsMatch(rg.Trim(), @"^\d{1,10}$"))
            return "O RG deve ter de 1 a 10 números.";
        if (string.IsNullOrWhiteSpace(tel) || !Regex.IsMatch(tel.Trim(), @"^[\d\s()\-+]{8,14}$"))
            return "Telefone inválido (8 a 14 caracteres: números, espaço, ( ) - +).";
        return null;
    }

    public static bool TentaPreco(string? texto, out decimal valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;
        return decimal.TryParse(texto.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    public static string? Produto(string? nome, string? tipo, string? preco, string? estoque)
    {
        if (string.IsNullOrWhiteSpace(nome)) return "Informe o nome do produto.";
        if (nome.Trim().Length > 50) return "O nome deve ter no máximo 50 caracteres.";
        if (string.IsNullOrWhiteSpace(tipo)) return "Informe o tipo.";
        if (tipo.Trim().Length > 50) return "O tipo deve ter no máximo 50 caracteres.";
        if (!TentaPreco(preco, out var p) || p <= 0) return "O preço deve ser um número maior que zero.";
        if (!int.TryParse(estoque, out var q) || q < 0) return "O estoque deve ser um número inteiro maior ou igual a zero.";
        return null;
    }

    public static string? Compra(Cliente? cliente, DateTime data)
    {
        if (cliente == null) return "Selecione um cliente.";
        if (data.Date > DateTime.Today) return "A data da compra não pode ser futura.";
        return null;
    }

    public static string? Item(Produto? produto, string? quantidade)
    {
        if (produto == null) return "Selecione um produto.";
        if (!int.TryParse(quantidade, out var q) || q <= 0) return "A quantidade deve ser um inteiro maior que zero.";
        return null;
    }
}
