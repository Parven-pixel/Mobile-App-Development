using System;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Unique_App
{
    public partial class App : Application
    {



        public App()
        {
            Device.SetFlags(new string[] { "Shapes_Experimental" });
     
            InitializeComponent();

            //MainPage = new MainPage();
           

            if (!string.IsNullOrEmpty(Preferences.Get("MyFirebaseRefreshToken", "")))
            {
                MainPage = new NavigationPage(new Menu())
                {
                    BarBackgroundColor = Color.FromHex("#9516F8"),
                    BarTextColor = Color.White,
                    BackgroundColor=Color.White,
                    
                };
            }
            else
            {
                MainPage = new NavigationPage(new MainPage());
            
            }
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }

       

    }
}
