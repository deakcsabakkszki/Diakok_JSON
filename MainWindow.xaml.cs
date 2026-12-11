using System.IO;
using System.Text;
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
       
                var a = JsonSerializer.Deserialize<List<Diak>>(diakokstring);
                dataGrid.ItemsSource = a;
            
        }
    }
}