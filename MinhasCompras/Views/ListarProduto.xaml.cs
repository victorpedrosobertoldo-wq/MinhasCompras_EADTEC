using MinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MinhasCompras.Views;

public partial class ListarProduto : ContentPage
{
	ObservableCollection<Produto> lista = new ObservableCollection<Produto>();



    public ListarProduto()
	{
		InitializeComponent();
	
        lst_produtos.ItemsSource = lista;
    }

    protected async override void OnAppearing()
    {
        List<Produto> tmp = await App.Db.GetAll();
    
        tmp.ForEach ( i => lista.Add(i));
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
        double soma = lista.Sum(i => i.Total);

        string msg = $"o Total é {soma:c}";

        DisplayAlertAsync("Total Dos Produtos", msg, "ok");
    }

    private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        string q = e.NewTextValue;

        lista.Clear();

        List<Produto> tmp = await App.Db.search(q);

        tmp.ForEach(i => lista.Add(i));

    }

    private void MenuItem_Clicked(object sender, EventArgs e)
    {
        
    }
}