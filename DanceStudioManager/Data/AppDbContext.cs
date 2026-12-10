using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;
using Microsoft.EntityFrameworkCore;

namespace DanceStudioManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Tancerz> Tancerze { get; set; }
        public DbSet<GrupaTanczna> GrupyTaneczne { get; set; }
        public DbSet<ZapisDoGrupy> ZapisyDoGrup { get; set; }
        public DbSet<Zajecie> Zajecia { get; set; }
        public DbSet<Obecnosc> Obecnosci { get; set; }
        public DbSet<Platnosc> Platnosci { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Obecnosc>()
                .HasOne(o => o.Zajecie)
                .WithMany()
                .HasForeignKey(o => o.ZajeciaId);

            modelBuilder.Entity<Obecnosc>()
                .HasOne(o => o.Tancerz)
                .WithMany()
                .HasForeignKey(o => o.TancerzId);
        }
    }
    
}
