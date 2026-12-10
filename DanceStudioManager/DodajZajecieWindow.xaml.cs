
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager
{
    public partial class DodajZajecieWindow : Window
    {
        private int? _zajecieId;
        public DodajZajecieWindow()
        {
            InitializeComponent();
            Title = "Dodaj zajęcia";
            WczytajGrupy();
        }
        public DodajZajecieWindow(Zajecie zajecie) : this()
        {
            _zajecieId = zajecie.Id;

            Title = "Edytuj zajęcia";
            NaglowekTextBlock.Text = "Edytuj zajęcia";

            GrupaComboBox.SelectedValue = zajecie.GrupaTanecznaId;

            DzienComboBox.SelectedItem = DzienComboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(x => x.Content.ToString() == zajecie.DzienTygodnia);

            GodzinaTextBox.Text = zajecie.Godzina.ToString(@"hh\:mm");
            SalaTextBox.Text = zajecie.Sala;
        }
        private void WczytajGrupy()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            GrupaComboBox.ItemsSource = db.GrupyTaneczne
                .AsNoTracking()
                .ToList();

            GrupaComboBox.DisplayMemberPath = "Nazwa";
            GrupaComboBox.SelectedValuePath = "Id";
        }
        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            if (GrupaComboBox.SelectedValue == null)
            {
                MessageBox.Show("Wybierz grupę taneczną.");
                return;
            }

            if (DzienComboBox.SelectedItem is not ComboBoxItem wybranyDzien)
            {
                MessageBox.Show("Wybierz dzień tygodnia.");
                return;
            }

            if (!TimeSpan.TryParse(GodzinaTextBox.Text.Trim(), out TimeSpan godzina))
            {
                MessageBox.Show("Wpisz poprawną godzinę, np. 18:30.");
                return;
            }

            int grupaId = (int)GrupaComboBox.SelectedValue;
            string dzien = wybranyDzien.Content.ToString()!;
            string? sala = string.IsNullOrWhiteSpace(SalaTextBox.Text)
                ? null
                : SalaTextBox.Text.Trim();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            if (_zajecieId.HasValue)
            {
                var zajecie = db.Zajecia.Find(_zajecieId.Value);

                if (zajecie == null)
                {
                    MessageBox.Show("Nie znaleziono zajęć.");
                    return;
                }

                zajecie.GrupaTanecznaId = grupaId;
                zajecie.DzienTygodnia = dzien;
                zajecie.Godzina = godzina;
                zajecie.Sala = sala;

                MessageBox.Show("Zajęcia zostały zaktualizowane!");
            }
            else
            {
                var noweZajecie = new Zajecie
                {
                    GrupaTanecznaId = grupaId,
                    DzienTygodnia = dzien,
                    Godzina = godzina,
                    Sala = sala
                };

                db.Zajecia.Add(noweZajecie);

                MessageBox.Show("Zajęcia zostały dodane!");
            }

            db.SaveChanges();

            DialogResult = true;
            Close();
        }
    }
}
