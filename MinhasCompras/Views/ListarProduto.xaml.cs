namespace MinhasCompras.Views;

public partial class ListarProduto : ContentPage
{
	public ListarProduto()
	{
		InitializeComponent();
	}

    private void Adicionar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Navigation.PushAsync(new Views.NovoProduto());
        } catch (Exception ex) 
        {
            DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }
    private void Somar_Clicked(object sender, EventArgs e)
    {

    }
}