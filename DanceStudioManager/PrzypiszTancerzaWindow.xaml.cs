
using System;
using System.Linq;
using System.Windows;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using DanceStudioManager.Services;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager
{
    public partial class PrzypiszTancerzaWindow : Window
    {
        public PrzypiszTancerzaWindow()
        {
            InitializeComponent();
            WczytajTancerzy();
            WczytajGrupy();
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

        private void WczytajGrupy()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            GrupaComboBox.ItemsSource = db.GrupyTaneczne
                .AsNoTracking()
                .ToList();
        }

        private void Przypisz_Click(object sender, RoutedEventArgs e)
        {
            if (TancerzComboBox.SelectedValue == null ||
                GrupaComboBox.SelectedValue == null)
            {
                MessageBox.Show("Wybierz tancerza i grupê.");
                return;
            }

            int tancerzId = (int)TancerzComboBox.SelectedValue;
            int grupaId = (int)GrupaComboBox.SelectedValue;

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var service = new PrzypisywanieTancerzyService(db);

            bool wynik = service.PrzypiszTancerza(tancerzId, grupaId);

            if (!wynik)
            {
                MessageBox.Show("Ten tancerz jest ju¿ przypisany do tej grupy.");
                return;
            }

            MessageBox.Show("Tancerz zosta³ przypisany do grupy!");

            DialogResult = true;
            Close();
        }
    }
}
