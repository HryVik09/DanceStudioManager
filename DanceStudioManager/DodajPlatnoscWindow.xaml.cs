
using System;
using System.Linq;
using System.Windows;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using Microsoft.EntityFrameworkCore;
using DanceStudioManager.Services;

namespace DanceStudioManager
{
    public partial class DodajPlatnoscWindow : Window
    {
        private readonly int? _platnoscId;

        public DodajPlatnoscWindow()
        {
            InitializeComponent();
            WczytajTancerzy();
        }

        public DodajPlatnoscWindow(Platnosc platnosc)
        {
            InitializeComponent();

            _platnoscId = platnosc.Id;

            WczytajTancerzy();

            TancerzComboBox.SelectedValue = platnosc.TancerzId;
            MiesiacTextBox.Text = platnosc.Miesiac;
            KwotaTextBox.Text = platnosc.Kwota.ToString();
            CzyOplaconoCheckBox.IsChecked = platnosc.CzyOplacono;

            Title = "Edytuj płatność";
        }

        private void WczytajTancerzy()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var tancerze = db.Tancerze
                .AsNoTracking()
                .ToList()
                .Select(t => new
                {
                    t.Id,
                    PelneImie = t.Imie + " " + t.Nazwisko
                })
                .ToList();

            TancerzComboBox.ItemsSource = tancerze;
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            if (TancerzComboBox.SelectedValue == null)
            {
                MessageBox.Show("Wybierz tancerza.");
                return;
            }

            string miesiac = MiesiacTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(miesiac))
            {
                MessageBox.Show("Wpisz miesiąc.");
                return;
            }

            if (!decimal.TryParse(
                KwotaTextBox.Text.Trim().Replace(',', '.'),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal kwota) || kwota <= 0)
            {
                MessageBox.Show("Wpisz prawidłową kwotę.");
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var service = new PlatnosciService(db);

            int tancerzId = (int)TancerzComboBox.SelectedValue;
            bool czyOplacono = CzyOplaconoCheckBox.IsChecked == true;

            bool wynik;

            if (_platnoscId.HasValue)
            {
                wynik = service.EdytujPlatnosc(
                    _platnoscId.Value, tancerzId, miesiac, kwota, czyOplacono);
            }
            else
            {
                wynik = service.DodajPlatnosc(
                    tancerzId, miesiac, kwota, czyOplacono);
            }

            if (!wynik)
            {
                MessageBox.Show("Nie udało się zapisać płatności.");
                return;
            }

            MessageBox.Show("Płatność została zapisana!");
            DialogResult = true;
            Close();
        }
    }
}

