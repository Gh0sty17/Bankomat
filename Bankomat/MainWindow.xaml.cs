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

namespace Bankomat
{
    public partial class MainWindow : Window
    {
        private const string CorrectPin = "1234";
        private decimal saldo = 1000;
        private bool zalogowany = false;

        public MainWindow()
        {
            InitializeComponent();
            OdswiezSaldo();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (PinBox.Password == CorrectPin)
            {
                zalogowany = true;
                MessageBox.Show("Zalogowano");
                OdswiezSaldo();
            }
            else
            {
                MessageBox.Show("Błędny PIN");
            }
        }

        private void Wplata_Click(object sender, RoutedEventArgs e)
        {
            if (!zalogowany)
            {
                MessageBox.Show("Najpierw się zaloguj");
                return;
            }

            if (decimal.TryParse(KwotaBox.Text, out decimal kwota) && kwota > 0)
            {
                saldo += kwota;
                OdswiezSaldo();
            }
            else
            {
                MessageBox.Show("Nieprawidłowa kwota");
            }
        }

        private void Wyplata_Click(object sender, RoutedEventArgs e)
        {
            if (!zalogowany)
            {
                MessageBox.Show("Najpierw się zaloguj");
                return;
            }

            if (decimal.TryParse(KwotaBox.Text, out decimal kwota) && kwota > 0)
            {
                if (kwota <= saldo)
                {
                    saldo -= kwota;
                    OdswiezSaldo();
                }
                else
                {
                    MessageBox.Show("Brak środków");
                }
            }
            else
            {
                MessageBox.Show("Nieprawidłowa kwota");
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            zalogowany = false;
            PinBox.Password = "";
            SaldoText.Text = "Saldo: ---";
            MessageBox.Show("Wylogowano");
        }

        private void OdswiezSaldo()
        {
            SaldoText.Text = zalogowany ? $"Saldo: {saldo} zł" : "Saldo: ---";
        }
    }
}