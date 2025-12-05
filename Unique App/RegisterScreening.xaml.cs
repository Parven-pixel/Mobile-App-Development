using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Unique_App
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterScreening : ContentPage
    {
        //FirebaseHelper firebaseHelper = new FirebaseHelper();
        public RegisterScreening()
        {
            InitializeComponent();

            Picker.Items.Add("25-1-2021");
            Picker.Items.Add("26-1-2021");
            Picker.Items.Add("27-1-2021");

            Picker2.Items.Add("8:00AM");
            Picker2.Items.Add("12:00PM");
            Picker2.Items.Add("3.00PM");
        }

        async  void btnSave_Clicked(object sender, EventArgs e)
        {
            var date = Picker.Items[Picker.SelectedIndex];
            string time = Picker2.Items[Picker2.SelectedIndex];
            //await firebaseHelper.AddRecord(date, time);
            //await DisplayAlert("Record Saved", "Record has been saved", "OK");
            await Navigation.PushAsync(new StationPage(date,time));
        }

        private void Picker2_SelectedIndexChanged(object sender, EventArgs e)
        {    
        }

        private void Picker_SelectedIndexChanged(object sender, EventArgs e)
        {            
        }
    }
}