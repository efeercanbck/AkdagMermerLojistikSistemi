using System.Windows;
using System.Windows.Controls;

namespace AkdagMermerLojistikSistemi.ui
{
    public partial class GirisPenceresi : Window
    {
        public GirisPenceresi()
        {
            InitializeComponent();
        }

        private void BtnGirisYap_Click(object sender, RoutedEventArgs e)
        {
            string yetki = (CmbYetki.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            string girilenIsim = TxtKullaniciAdi.Text.Trim();

            switch (yetki)
            {
                case "Filo Müdürü":
                    var fmPencere = new FiloMuduruPenceresi(girilenIsim);
                    fmPencere.Show();
                    this.Close();
                    break;

                case "Bakım Sorumlusu":
                case "Lojistik / Operasyon Sorumlusu":
                    var bsPencere = new BakimSorumlusuPenceresi();
                    bsPencere.Show();
                    this.Close();
                    break;

                case "Kantar Operatörü":
                case "Sürücü / Şoför":
                    MessageBox.Show($"{yetki} modülü proje ortağının (A kişisi) ekranına bağlanacaktır.",
                                    "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
            }
        }
    }
}