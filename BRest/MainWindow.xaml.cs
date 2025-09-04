using BRest.Database;
using Microsoft.Win32;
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
using Wpf.Ui.Controls;

namespace BRest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            AccessJson.WriteListInFile(AccessDataBase.GetPeople());
        }

        private void btn_openFileDialog_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog()
            {
                Title = "Json Datei öffnen",
                Filter = "Json-Files *.json | *.json*",
                Multiselect = false,
            };
            if (dialog.ShowDialog() == true)
            {
                var people = AccessJson.GetPeople(dialog.FileName);
                foreach (var person in people)
                {
                    person.Phone = Regex.EditPhoneNumber(person.Phone);
                    person.MailAnbieter = Regex.GetEmailDomain(person.Email);
                }
                dg_people.ItemsSource = people;
            }
        }
    }
}