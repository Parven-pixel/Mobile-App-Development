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





    public partial class StationPage : ContentPage
    {
       string Stdate;
        string Sttime;

        FirebaseHelper firebaseHelper = new FirebaseHelper();

        public StationPage( string date, string time)
        {
            InitializeComponent();

            Stdate = date;
            Sttime = time;

        
        }

        

         void startDatePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
           var startDatePicker = e.NewDate.ToString();
           // string Sdate = e.ToString();
        }

        async void endDatePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            var endDatePicker = e.NewDate.ToString();
            //string Edate = e.ToString();
        }

        public async void btnSave_Clicked(object sender, EventArgs e)
        {
            var Sdate = startDatePicker.Date.ToString("dd/MM/yyyy");
            var Edate = endDatePicker.Date.ToString("dd/MM/yyyy");
            //await DisplayAlert("Record Saved", "Record has been saved", "OK");
            // await Navigation.PushAsync(new ContactUs_Page(Stdate, Sttime,Sdate, Edate));


            await firebaseHelper.AddRecord(Stdate, Sttime, Sdate, Edate);

            await DisplayAlert("Record Saved", "Your Record has been saved", "OK");
            await Navigation.PushAsync(new Menu());

        }
    }
    }
