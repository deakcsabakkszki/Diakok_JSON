using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Diakok_JSON
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Diak> diakok=new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
               string diakokstring = File.ReadAllText("diakok.json");
       
                diakok = JsonSerializer.Deserialize<List<Diak>>(diakokstring);
                dataGrid.ItemsSource = diakok;
            
        }

        private void hozzadas(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(
                new Nev(kereszt.Text, vezetek.Text)
                , telefon.Text,
                email.Text, 
                int.Parse(zsebpenz.Text), 
                telefontipus.Text);
            diakok.Add(uj);
            kiiras();
        }

        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                var d=dataGrid.SelectedItem as Diak;
                diakok.Remove(d);
                kiiras();
            }
        }
    }
}