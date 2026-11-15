using System.Linq.Expressions;
using SQLite;

namespace SQLApp.Data;

// Classe única de acesso ao banco (padrão Singleton).
// Os métodos são genéricos: o mesmo CRUD serve para as 4 tabelas.
public class Banco
{
    static Banco? _instancia;
    public static Banco Instancia => _instancia ??= new Banco();

    readonly SQLiteAsyncConnection _db;
    bool _pronto;

    Banco()
    {
        var caminho = Path.Combine(FileSystem.AppDataDirectory, "loja.db3");
        _db = new SQLiteAsyncConnection(caminho);
    }

    // Cria as tabelas na primeira vez que o banco é usado.
    async Task Init()
    {
        if (_pronto) return;
        await _db.CreateTableAsync<Models.Cliente>();
        await _db.CreateTableAsync<Models.Produto>();
        await _db.CreateTableAsync<Models.Compra>();
        await _db.CreateTableAsync<Models.ItemCompra>();
        _pronto = true;
    }

    // C - Create
    public async Task Inserir<T>(T obj) { await Init(); await _db.InsertAsync(obj); }
    // R - Read
    public async Task<List<T>> Listar<T>() where T : new() { await Init(); return await _db.Table<T>().ToListAsync(); }
    public async Task<List<T>> Buscar<T>(Expression<Func<T, bool>> filtro) where T : new()
    { await Init(); return await _db.Table<T>().Where(filtro).ToListAsync(); }
    // U - Update
    public async Task Atualizar<T>(T obj) { await Init(); await _db.UpdateAsync(obj); }
    // D - Delete
    public async Task Excluir<T>(T obj) { await Init(); await _db.DeleteAsync(obj); }
}
