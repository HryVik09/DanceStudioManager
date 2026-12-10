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
using DanceStudioManager.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using DanceStudioManager.Models;

namespace DanceStudioManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            WczytajStatystyki();
            WczytajNajblizszeZajecia();
        }
        private void WczytajTancerzy()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            string fraza = SzukajTextBox.Text.Trim();

            var zapytanie = db.Tancerze.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                zapytanie = zapytanie.Where(t =>
                    t.Imie.Contains(fraza) ||
                    t.Nazwisko.Contains(fraza));
            }

            TancerzeDataGrid.ItemsSource = zapytanie.ToList();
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

            string fraza = SzukajGrupyTextBox.Text.Trim();

            var zapytanie = db.GrupyTaneczne.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                zapytanie = zapytanie.Where(g =>
                    g.Nazwa.Contains(fraza));
            }

            GrupyDataGrid.ItemsSource = zapytanie.ToList();
        }
        private void WczytajGrafik()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            string fraza = SzukajGrafikTextBox.Text.Trim();

            var zapytanie = db.Zajecia
                .Include(z => z.GrupaTaneczna)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                zapytanie = zapytanie.Where(z =>
                    z.GrupaTaneczna.Nazwa.Contains(fraza) ||
                    z.DzienTygodnia.Contains(fraza) ||
                    (z.Sala != null && z.Sala.Contains(fraza)));
            }

            GrafikDataGrid.ItemsSource = zapytanie.ToList();
        }
        private void WczytajObecnosci()
        {
            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                ObecnosciDataGrid.ItemsSource = db.Obecnosci
                    .Include(o => o.Tancerz)
                    .Include(o => o.Zajecie)
                        .ThenInclude(z => z.GrupaTaneczna)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd ładowania obecności");
            }
        }
        private void WczytajZajeciaDoObecnosci()
        {
            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                var zajecia = db.Zajecia
                    .Include(z => z.GrupaTaneczna)
                    .AsNoTracking()
                    .ToList();

                ZajeciaObecnosciComboBox.ItemsSource = zajecia
                    .Select(z => new
                    {
                        z.Id,
                        Opis = z.GrupaTaneczna.Nazwa + " - " +
                               z.DzienTygodnia + " - " +
                               z.Godzina
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd ładowania zajęć");
            }
        }
        private void WczytajPlatnosci()
        {
            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                PlatnosciDataGrid.ItemsSource = db.Platnosci
                    .Include(p => p.Tancerz)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd ładowania płatności");
            }
        }
        private void SzukajTancerzy_Click(object sender, RoutedEventArgs e)
        {
            WczytajTancerzy();
        }
        private void SzukajGrupy_Click(object sender, RoutedEventArgs e)
        {
            WczytajGrupy();
        }
        private void SzukajGrafik_Click(object sender, RoutedEventArgs e)
        {
            WczytajGrafik();
        }
        private void DodajTancerza_Click(object sender, RoutedEventArgs e)
        {
            DodajTancerzaWindow okno = new DodajTancerzaWindow();

            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajTancerzy();
            }
        }
        private void DodajGrupe_Click(object sender, RoutedEventArgs e)
        {
            DodajGrupeWindow okno = new DodajGrupeWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajGrupy();
            }
        }
        private void DodajZajecia_Click(object sender, RoutedEventArgs e)
        {
            DodajZajecieWindow okno = new DodajZajecieWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajGrafik();
            }
        }
        
        private void EdytujTancerza_Click(object sender, RoutedEventArgs e)
        {
            if (TancerzeDataGrid.SelectedItem is not Tancerz wybranyTancerz)
            {
                MessageBox.Show("Najpierw wybierz tancerza z listy.");
                return;
            }

            DodajTancerzaWindow okno = new DodajTancerzaWindow(wybranyTancerz);

            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajTancerzy();
            }
        }
        private void EdytujGrupe_Click(object sender, RoutedEventArgs e)
        {
        

            if (GrupyDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Najpierw wybierz grupę z listy.");
                return;
            }

            var wybranaGrupa = (GrupaTanczna)GrupyDataGrid.SelectedItem;

           

            DodajGrupeWindow okno = new DodajGrupeWindow(wybranaGrupa);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajGrupy();
            }
        }
        private void EdytujZajecia_Click(object sender, RoutedEventArgs e)
        {
            if (GrafikDataGrid.SelectedItem is not Zajecie wybraneZajecie)
            {
                MessageBox.Show("Wybierz zajęcia do edycji.");
                return;
            }

            DodajZajecieWindow okno = new DodajZajecieWindow(wybraneZajecie);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajGrafik();
            }
        }
        private void UsunTancerza_Click(object sender, RoutedEventArgs e)
        {
            if (TancerzeDataGrid.SelectedItem is not Tancerz wybranyTancerz)
            {
                MessageBox.Show("Najpierw wybierz tancerza z listy.");
                return;
            }

            MessageBoxResult wynik = MessageBox.Show(
                $"Czy na pewno chcesz usunąć tancerza {wybranyTancerz.Imie} {wybranyTancerz.Nazwisko}?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik != MessageBoxResult.Yes)
            {
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            var tancerz = db.Tancerze.Find(wybranyTancerz.Id);

            if (tancerz != null)
            {
                int id = tancerz.Id;

                bool maZapisy = db.ZapisyDoGrup.Any(z => z.TancerzId == id);
                bool maObecnosci = db.Obecnosci.Any(o => o.TancerzId == id);
                bool maPlatnosci = db.Platnosci.Any(p => p.TancerzId == id);

                if (maZapisy || maObecnosci || maPlatnosci)
                {
                    MessageBox.Show(
                        "Nie można usunąć tego tancerza, ponieważ posiada powiązane zapisy, obecności lub płatności.",
                        "Nie można usunąć",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                db.Tancerze.Remove(tancerz);
                db.SaveChanges();

                MessageBox.Show("Tancerz został usunięty!");

                WczytajTancerzy();
            }
        }
        private void UsunGrupe_Click(object sender, RoutedEventArgs e)
        {
            if (GrupyDataGrid.SelectedItem is not GrupaTanczna wybranaGrupa)
            {
                MessageBox.Show("Najpierw wybierz grupę z listy.");
                return;
            }

            var wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tę grupę?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik == MessageBoxResult.Yes)
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
               .UseMySql(
                   "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                   new MySqlServerVersion(new Version(8, 4, 13))
               )
               .Options;

                        using var db = new AppDbContext(options);

                        var grupa = db.GrupyTaneczne.Find(wybranaGrupa.Id);

                        if (grupa != null)
                        {
                            db.GrupyTaneczne.Remove(grupa);
                            db.SaveChanges();

                            MessageBox.Show("Grupa została usunięta!");

                            WczytajGrupy();
                        }
            }
        }
        private void UsunZajecia_Click(object sender, RoutedEventArgs e)
        {
            if (GrafikDataGrid.SelectedItem is not Zajecie wybraneZajecie)
            {
                MessageBox.Show("Wybierz zajęcia do usunięcia.");
                return;
            }

            MessageBoxResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć wybrane zajęcia?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik != MessageBoxResult.Yes)
            {
                return;
            }

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var zajecie = db.Zajecia.Find(wybraneZajecie.Id);

            if (zajecie != null)
            {
                db.Zajecia.Remove(zajecie);
                db.SaveChanges();

                MessageBox.Show("Zajęcia zostały usunięte!");
                WczytajGrafik();
            }
        }
        private void UkryjWszystkieStrony()
        {
            StronaGlowna.Visibility = Visibility.Collapsed;
            StronaTancerze.Visibility = Visibility.Collapsed;
            StronaGrupy.Visibility = Visibility.Collapsed;
            StronaGrafik.Visibility = Visibility.Collapsed;
            StronaObecnosci.Visibility = Visibility.Collapsed;
            StronaPlatnosci.Visibility = Visibility.Collapsed;
        }
        private void ZapiszObecnosc_Click(object sender, RoutedEventArgs e)
        {
            if (DataObecnosciPicker.SelectedDate == null)
            {
                MessageBox.Show("Wybierz datę zajęć!");
                return;
            }

            if (ZajeciaObecnosciComboBox.SelectedValue == null)
            {
                MessageBox.Show("Wybierz zajęcia!");
                return;
            }

            ObecnosciDataGrid.CommitEdit(
                DataGridEditingUnit.Cell, true);

            DateTime data = DataObecnosciPicker.SelectedDate.Value.Date;
            int zajecieId = (int)ZajeciaObecnosciComboBox.SelectedValue;

            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                var lista = ObecnosciDataGrid.ItemsSource
                    .Cast<Obecnosc>()
                    .ToList();

                foreach (var osoba in lista)
                {
                    var istniejaca = db.Obecnosci.FirstOrDefault(o =>
                        o.TancerzId == osoba.TancerzId &&
                        o.ZajeciaId == zajecieId &&
                        o.Data == data);

                    if (istniejaca == null)
                    {
                        db.Obecnosci.Add(new Obecnosc
                        {
                            TancerzId = osoba.TancerzId,
                            ZajeciaId = zajecieId,
                            Data = data,
                            CzyObecny = osoba.CzyObecny
                        });
                    }
                    else
                    {
                        istniejaca.CzyObecny = osoba.CzyObecny;
                    }
                }

                db.SaveChanges();

                MessageBox.Show("Obecności zostały zapisane!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd zapisu");
            }
        }

        private void EdytujObecnosc_Click(object sender, RoutedEventArgs e)
        {
            if (ObecnosciDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Wybierz obecność do edycji!");
                return;
            }

            var wybranaObecnosc = ObecnosciDataGrid.SelectedItem as Obecnosc;

            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                var obecnosc = db.Obecnosci
                    .FirstOrDefault(o => o.Id == wybranaObecnosc.Id);

                if (obecnosc == null)
                {
                    MessageBox.Show("Nie znaleziono obecności.");
                    return;
                }

                obecnosc.CzyObecny = wybranaObecnosc.CzyObecny;

                db.SaveChanges();

                MessageBox.Show("Obecność została zaktualizowana!");

                WczytajObecnosci();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd edycji");
            }
        }
        private void StronaGlowna_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaGlowna.Visibility = Visibility.Visible;
        }

        private void Tancerze_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaTancerze.Visibility = Visibility.Visible;
            WczytajTancerzy();
        }

        private void Grupy_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaGrupy.Visibility = Visibility.Visible;
            WczytajGrupy();
        }

        private void Grafik_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaGrafik.Visibility = Visibility.Visible;
            WczytajGrafik();
        }

        private void Obecnosci_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaObecnosci.Visibility = Visibility.Visible;
            WczytajObecnosci();
            WczytajZajeciaDoObecnosci();
        }

        private void Platnosci_Click(object sender, RoutedEventArgs e)
        {
            UkryjWszystkieStrony();
            StronaPlatnosci.Visibility = Visibility.Visible;
            WczytajPlatnosci();
        }
        private void ZajeciaObecnosciComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
                {
                    if (ZajeciaObecnosciComboBox.SelectedValue == null)
                        return;

                    int zajecieId = (int)ZajeciaObecnosciComboBox.SelectedValue;

                    try
                    {
                        var options = new DbContextOptionsBuilder<AppDbContext>()
                            .UseMySql(
                                "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#",
                                new MySqlServerVersion(new Version(8, 4, 13)))
                            .Options;

                        using var db = new AppDbContext(options);

                        var zajecie = db.Zajecia
                            .FirstOrDefault(z => z.Id == zajecieId);

                        if (zajecie == null)
                            return;

                        var tancerze = db.ZapisyDoGrup
                            .Where(z => z.GrupaTanecznaId == zajecie.GrupaTanecznaId)
                            .Include(z => z.Tancerz)
                            .Select(z => z.Tancerz)
                            .AsNoTracking()
                            .ToList();

                // Na razie wyświetlimy tancerzy w tabeli.
                        ObecnosciDataGrid.ItemsSource = tancerze.Select(t => new Obecnosc
                        {
                            TancerzId = t.Id,
                            Tancerz = t,
                            ZajeciaId = zajecieId,
                            Data = DataObecnosciPicker.SelectedDate ?? DateTime.Today,
                            CzyObecny = false
                        }).ToList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Błąd ładowania tancerzy");
                    }
         }
        private void SzukajPlatnosci_Click(object sender, RoutedEventArgs e)
        {
            string szukanaFraza = SzukajPlatnosciTextBox.Text.Trim().ToLower();

            try
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseMySql(
                        "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                        new MySqlServerVersion(new Version(8, 4, 13)))
                    .Options;

                using var db = new AppDbContext(options);

                var platnosci = db.Platnosci
                    .Include(p => p.Tancerz)
                    .AsNoTracking()
                    .ToList();

                PlatnosciDataGrid.ItemsSource = platnosci
                    .Where(p =>
                        p.Tancerz.Imie.ToLower().Contains(szukanaFraza) ||
                        p.Tancerz.Nazwisko.ToLower().Contains(szukanaFraza))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd wyszukiwania");
            }
        }

        private void DodajPlatnosc_Click(object sender, RoutedEventArgs e)
        {
            DodajPlatnoscWindow okno = new DodajPlatnoscWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajPlatnosci();
            }
        }

        private void EdytujPlatnosc_Click(object sender, RoutedEventArgs e)
        {
            if (PlatnosciDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Wybierz płatność do edycji.");
                return;
            }

            var platnosc = PlatnosciDataGrid.SelectedItem as Platnosc;

            DodajPlatnoscWindow okno = new DodajPlatnoscWindow(platnosc);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajPlatnosci();
            }
        }

        private void UsunPlatnosc_Click(object sender, RoutedEventArgs e)
        {
            if (PlatnosciDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Wybierz płatność do usunięcia.");
                return;
            }

            var wybranaPlatnosc = PlatnosciDataGrid.SelectedItem as Platnosc;

            MessageBoxResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć tę płatność?",
                "Potwierdzenie",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik != MessageBoxResult.Yes)
                return;

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var platnosc = db.Platnosci.Find(wybranaPlatnosc.Id);

            if (platnosc != null)
            {
                db.Platnosci.Remove(platnosc);
                db.SaveChanges();

                MessageBox.Show("Płatność została usunięta!");
                WczytajPlatnosci();
            }
        }
        private void PrzypiszTancerza_Click(object sender, RoutedEventArgs e)
        {
            PrzypiszTancerzaWindow okno = new PrzypiszTancerzaWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajGrupy();
            }
        }
        private void WczytajStatystyki()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            LiczbaTancerzyTextBlock.Text = db.Tancerze.Count().ToString();
            LiczbaGrupTextBlock.Text = db.GrupyTaneczne.Count().ToString();
            LiczbaZajecTextBlock.Text = db.Zajecia.Count().ToString();
            LiczbaOplaconychTextBlock.Text = db.Platnosci
                .Count(p => p.CzyOplacono)
                .ToString();

            LiczbaNieoplaconychTextBlock.Text = db.Platnosci
                .Count(p => !p.CzyOplacono)
                .ToString();
        }
        private void WczytajNajblizszeZajecia()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13)))
                .Options;

            using var db = new AppDbContext(options);

            var zajecia = db.Zajecia
                .Include(z => z.GrupaTaneczna)
                .AsNoTracking()
                .ToList()
                .OrderBy(z => z.DzienTygodnia == "Poniedziałek" ? 1 :
                              z.DzienTygodnia == "Wtorek" ? 2 :
                              z.DzienTygodnia == "Środa" ? 3 :
                              z.DzienTygodnia == "Czwartek" ? 4 :
                              z.DzienTygodnia == "Piątek" ? 5 :
                              z.DzienTygodnia == "Sobota" ? 6 : 7)
                .ThenBy(z => z.Godzina)
                .Select(z => new
                {
                    Grupa = z.GrupaTaneczna.Nazwa,
                    Szczegoly = z.DzienTygodnia + " | " +
                                z.Godzina.ToString(@"hh\:mm") +
                                (string.IsNullOrEmpty(z.Sala) ? "" : " | Sala: " + z.Sala)
                })
                .ToList();

            NajblizszeZajeciaItemsControl.ItemsSource = zajecia;
        }
    }
}