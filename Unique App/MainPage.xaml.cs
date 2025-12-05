using Firebase.Auth;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Unique_App
{

    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage
    {
        //FirebaseHelper firebaseHelper2 = new FirebaseHelper();

        public string WebAPIkey = "AIzaSyC3-gP3AHj9JXGh03l-KNo7beA3L9_Jsz8";

        public MainPage()
        {
            InitializeComponent();

            

        }

        async void loginbutton_Clicked(object sender, EventArgs e)
        {
            var authProvider = new FirebaseAuthProvider(new FirebaseConfig(WebAPIkey));
            try
            {
                var auth = await authProvider.SignInWithEmailAndPasswordAsync(UserLoginEmail.Text, UserLoginPassword.Text);
                var content = await auth.GetFreshAuthAsync();
                var serializedcontnet = JsonConvert.SerializeObject(content);
                Preferences.Set("MyFirebaseRefreshToken", serializedcontnet);
                await Navigation.PushAsync(new Menu());
                
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Alert", "Invalid useremail or password", "OK");
            }
        }

        async void signupbutton_Clicked(object sender, EventArgs e)
        {
           
        }
    }
}
