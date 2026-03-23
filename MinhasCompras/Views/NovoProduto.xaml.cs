using MinhasCompras.Models;

namespace MinhasCompras.Views;

public partial class NovoProduto : ContentPage
{
    public NovoProduto()
    {
        InitializeComponent();
    }

    private async void Salvar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Produto p = new Produto
            {
                Descricao = DescricaoEntry.Text,
                Quantidade = Convert.ToDouble(QuantidadeEntry.Text),
                Preco = Convert.ToDouble(PrecoUnitarioEntry.Text)

            };
            
            await App.Db.insert(p);
            await DisplayAlertAsync("Sucesso", "Produto Incerido", "OK");
            await Navigation.PopAsync();


        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }





}
