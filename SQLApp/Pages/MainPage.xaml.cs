namespace SQLApp;

public partial class MainPage : ContentPage
{
    public MainPage() { InitializeComponent(); }

    async void OnClientes(object s, EventArgs e) => await Shell.Current.GoToAsync("clientes");
    async void OnProdutos(object s, EventArgs e) => await Shell.Current.GoToAsync("produtos");
    async void OnCompras(object s, EventArgs e) => await Shell.Current.GoToAsync("compras");
}
