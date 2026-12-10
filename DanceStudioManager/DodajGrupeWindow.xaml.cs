
using System;
using System.Windows;
using System.Windows.Controls;
using DanceStudioManager.Data;
using DanceStudioManager.Models;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager
{
    public partial class DodajGrupeWindow : Window
    {
        private readonly int? _grupaId;

        public DodajGrupeWindow()
        {
            InitializeComponent();
        }

        public DodajGrupeWindow(GrupaTanczna grupa)
        {
            InitializeComponent();

           
            _grupaId = grupa.Id;

            NazwaTextBox.Text = grupa.Nazwa;

            foreach (ComboBoxItem element in PoziomComboBox.Items)
            {
                if (element.Content.ToString() == grupa.Poziom)
                {
                    PoziomComboBox.SelectedItem = element;
                    break;
                }
            }

            Title = "Edytuj grupę";
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(nazwa))
            {
                MessageBox.Show("Wpisz nazwę grupy.");
                return;
            }

            if (PoziomComboBox.SelectedItem is not ComboBoxItem wybranyPoziom)
            {
                MessageBox.Show("Wybierz poziom zaawansowania.");
                return;
            }

            string poziom = wybranyPoziom.Content.ToString();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            if (_grupaId.HasValue)
            {
                // Edytowanie istniejącej grupy
                var grupa = db.GrupyTaneczne.Find(_grupaId.Value);

                if (grupa == null)
                {
                    MessageBox.Show("Nie znaleziono grupy.");
                    return;
                }

                grupa.Nazwa = nazwa;
                grupa.Poziom = poziom;

                db.SaveChanges();

                MessageBox.Show("Dane grupy zostały zaktualizowane!");
            }
            else
            {
                // Dodawanie nowej grupy
                var nowaGrupa = new GrupaTanczna
                {
                    Nazwa = nazwa,
                    Poziom = poziom
                };

                db.GrupyTaneczne.Add(nowaGrupa);
                db.SaveChanges();

                MessageBox.Show("Grupa została dodana!");
            }

            DialogResult = true;
            Close();
        }
    }
}
