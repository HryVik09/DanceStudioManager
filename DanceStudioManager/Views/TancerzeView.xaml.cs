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
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DanceStudioManager.Views
{
    /// <summary>
    /// Logika interakcji dla klasy TancerzeView.xaml
    /// </summary>
    public partial class TancerzeView : Window
    {
        public TancerzeView()
        {
            InitializeComponent();
            ZaladujTancerzy();
        }
        private void ZaladujTancerzy()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(
                    "Server=127.0.0.1;Port=3306;Database=DanceStudioManager;User=root;Password=Fd3633221#;",
                    new MySqlServerVersion(new Version(8, 4, 13))
                )
                .Options;

            using var db = new AppDbContext(options);

            TancerzeDataGrid.ItemsSource = db.Tancerze.ToList();
        }
    }
}
