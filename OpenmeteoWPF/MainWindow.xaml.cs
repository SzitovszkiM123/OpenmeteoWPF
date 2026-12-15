using OpenmeteoWPF.Model;
using OpenmeteoWPF.Service;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OpenmeteoWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        HttpClient client = new HttpClient();
        public Hetnapos data = null;
        public Idokod kod = null;
        private string hetnapos_url = "https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=temperature_2m,precipitation,wind_direction_10m";

        private string kod_url = "https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=weather_code";

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
            LoadIdokod();
        }

        private async void LoadOpenMeteo()
        {
            data = await HetnaposService.GetHetnapos(hetnapos_url);
            if (data != null)
            {
                List<string> napok = new List<string>();
                List<string> orak = new List<string>();
                foreach (var d in data.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    ora.Items.Add(d.Split("T")[1]);
                }

                nap.ItemsSource = napok.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private async Task LoadIdokod()
        {
            try
            {
                kod = await IdokodService.GetIdokod(kod_url);
                GetHo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az időjárási kód betöltésekor:\n" + ex.Message);
            }
        }

        private void GetHo()
        {
            try
            {
                if (data != null)
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = data.hourly.temperature_2m[index] + "C";
                    csap.Content = data.hourly.precipitation[index] + "mm";

                    if (kod?.hourly?.weather_code != null && index < kod.hourly.weather_code.Count)
                    {
                        kodSzoveg.Content = IdokodLeiro.Leir(kod.hourly.weather_code[index]);
                    }

                    double irany = data.hourly.wind_direction_10m[index];
                    string[] egtajak = { "északi", "északkeleti", "keleti", "délkeleti", "déli", "délnyugati", "nyugati", "északnyugati" };
                    szel.Content = $"{egtajak[(int)Math.Round(irany / 45.0) % 8]} szél ({irany}°)";
                    forgat.Angle = irany + 180;

                }
            }
            catch (ArgumentOutOfRangeException ex)
            {

            }
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }
    }
}