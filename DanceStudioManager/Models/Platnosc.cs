using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;

namespace DanceStudioManager.Models
{
    public class Platnosc
    {
        public int Id { get; set; }
        public int TancerzId { get; set; }
        public string Miesiac { get; set; }
        public decimal Kwota { get; set; }
        public bool CzyOplacono { get; set; }

        public Tancerz Tancerz { get; set; }
    }
}
