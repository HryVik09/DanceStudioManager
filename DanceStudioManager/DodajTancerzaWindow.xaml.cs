using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace DanceStudioManager
{
    /// <summary>
    /// Logika interakcji dla klasy DodajTancerzaWindow.xaml
    /// </summary>
    public partial class DodajTancerzaWindow : Window
    {
        private readonly int? _tancerzId;
        public DodajTancerzaWindow()
        {
            InitializeComponent();
        }
        public DodajTancerzaWindow(Tancerz tancerz)
        {
            InitializeComponent();

            _tancerzId = tancerz.Id;

            ImieTextBox.Text = tancerz.Imie;
            NazwiskoTextBox.Text = tancerz.Nazwisko;
            TelefonTextBox.Text = tancerz.Telefon ?? "";

            Title = "Edytuj tancerza";
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            string imie = ImieTextBox.Text.Trim();
            string nazwisko = NazwiskoTextBox.Text.Trim();
            string telefon = TelefonTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(imie) ||
                string.IsNullOrWhiteSpace(nazwisko))
            {
                MessageBox.Show("Wypełnij imię i nazwisko.");
                return;
            }
            if (!Regex.IsMatch(imie, @"^[\p{L}\s-]+$") ||
                !Regex.IsMatch(nazwisko, @"^[\p{L}\s-]+$"))
            {
                MessageBox.Show("Imię i nazwisko mogą zawierać tylko litery, spacje i myślniki.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(telefon))
            {
                if (!Regex.IsMatch(telefon, @"^\+?[0-9 ]+$"))
                {
                    MessageBox.Show("Numer telefonu może zawierać tylko cyfry, spacje i znak +.");
                    return;
                }

                string cyfryTelefonu = telefon.Replace(" ", "").Replace("+", "");

                if (cyfryTelefonu.Length < 9 || cyfryTelefonu.Length > 15)
                {
                    MessageBox.Show("Numer telefonu musi zawierać od 9 do 15 cyfr.");
                    return;
                }
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            if (_tancerzId.HasValue)
            {
                // Edytowanie istniejącego tancerza
                var tancerz = db.Tancerze.Find(_tancerzId.Value);

                if (tancerz == null)
                {
                    MessageBox.Show("Nie znaleziono tancerza.");
                    return;
                }

                tancerz.Imie = imie;
                tancerz.Nazwisko = nazwisko;
                tancerz.Telefon = string.IsNullOrWhiteSpace(telefon)
                    ? null
                    : telefon;

                db.SaveChanges();

                MessageBox.Show("Dane tancerza zostały zaktualizowane!");
            }
            else
            {
                // Dodawanie nowego tancerza
                var nowyTancerz = new Tancerz
                {
                    Imie = imie,
                    Nazwisko = nazwisko,
                    Telefon = string.IsNullOrWhiteSpace(telefon)
                        ? null
                        : telefon
                };

                db.Tancerze.Add(nowyTancerz);
                db.SaveChanges();

                MessageBox.Show("Tancerz został dodany!");
            }

            DialogResult = true;
            Close();
        }
    }
}
