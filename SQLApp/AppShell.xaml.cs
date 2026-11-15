namespace SQLApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // Rotas das páginas abertas pelo menu principal
        Routing.RegisterRoute("clientes", typeof(ClientesPage));
        Routing.RegisterRoute("produtos", typeof(ProdutosPage));
        Routing.RegisterRoute("compras", typeof(ComprasPage));
    }
}
