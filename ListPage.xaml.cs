using Microsoft.Maui.Controls;
using Tocaciu_NiculinaLarisa_Lab7.Models;
using Tocaciu_NiculinaLarisa_Lab7.Data;

namespace Tocaciu_NiculinaLarisa_Lab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
        {
            BindingContext = new Product()
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();

        ShopPicker.ItemsSource = (System.Collections.IList)items;

        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem != null)
        {
            var selectedProduct = listView.SelectedItem as Product;
            var currentList = (ShopList)BindingContext;

            await App.Database.DeleteListProductAsync(currentList.ID, selectedProduct.ID);
            listView.ItemsSource = await App.Database.GetListProductsAsync(currentList.ID);
            listView.SelectedItem = null;
        }
        else
        {
            await DisplayAlert("Error", "Please select a product to delete", "OK");
        }
    }
}