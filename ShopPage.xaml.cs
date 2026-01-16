using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Tocaciu_NiculinaLarisa_Lab7.Models;
using Plugin.LocalNotification;

namespace Tocaciu_NiculinaLarisa_Lab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        bool answer = await DisplayAlert("Confirmare", "Esti sigur ca vrei sa stergi acest magazin?", "Da", "Nu");

        if (answer)
        {

            await App.Database.DeleteShopAsync(shop);

            await Navigation.PopAsync();
        }
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
        var location = locations?.FirstOrDefault();

        var myLocation = new Location(46.7731796289, 23.6213886738);

        if (location != null)
        {
            var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);

            if (distance < 4)
            {
                await LocalNotificationCenter.Current.RequestNotificationPermission();

                var request = new NotificationRequest
                {
                    NotificationId = 1337,
                    Title = "Ai de facut cumparaturi in apropiere!",
                    Description = address,
                    BadgeNumber = 1,
                };
                LocalNotificationCenter.Current.Show(request);
            }

            await Map.OpenAsync(location, options);
        }
    }
}