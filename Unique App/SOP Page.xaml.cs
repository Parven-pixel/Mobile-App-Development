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
    public partial class SOP_Page : ContentPage
    {
        public SOP_Page()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Browser.OpenAsync("https://www.uniten.edu.my/media/4316/sop-fasiliti-sukan-uniten-fasa-2.pdf",BrowserLaunchMode.SystemPreferred);
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            await Browser.OpenAsync("https://asset.mkn.gov.my/web/wp-content/uploads/sites/3/2020/07/SOP-Sektor-Pengajian-Tinggi-8-Julai-2020.pdf", BrowserLaunchMode.SystemPreferred);
        }
    }
}