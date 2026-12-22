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

                case "Müşteri":
                    var MusteriPenceresi = new MusteriPaneli();
                    MusteriPenceresi.Show();
                    this.Close();
                    break;

                case "Bakım Sorumlusu":
                    var bsPencere = new BakimSorumlusuPenceresi();
                    bsPencere.Show();
                    this.Close();
                    break;

                case "Sevk Planlayıcı":
                    var SpPencere = new SevkPlanlayiciPaneli();
                    SpPencere.Show();
                    this.Close();
                    break;
                case "Sürücü":
                    var SurucuPencere = new SurucuPaneli();
                    SurucuPencere.Show();
                    this.Close();
                    break;
            }
        }
    }
}