using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Unique_App
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ContactUs_Page : ContentPage
    {
        private object EntryNumber= "+603-8921 2020";
        private string EntrySubject="UNIQU APP : ";
        private string EntryEmail = "haron@uniten.edu.my";

        public ContactUs_Page()
        {
            InitializeComponent();
        }

        

        private void Button_Clicked(object sender, EventArgs e)
        {

        }



        private void Button_Clicked_1(object sender, EventArgs e)
        {
            try
            {
                PhoneDialer.Open((string)EntryNumber);
            }
            catch (Exception ex)
            {
                DisplayAlert("Unable to call", "Try again later !", "OK");
            }
        }

        private async void Button_Clicked_2(object sender, EventArgs e)
        {
            var location = new Location(2.970040, 101.729749);
            var options = new MapLaunchOptions { Name = "Ilmu Student Apartment" };

            try
            {
                await Map.OpenAsync(location, options);
            }
            catch (Exception ex)
            {
                // No map application available to open
            }
        }

        private async void Button_Clicked_3(object sender, EventArgs e)
        {
            await Email.ComposeAsync(EntrySubject, "", EntryEmail);
        }
    }
}