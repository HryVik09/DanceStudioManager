using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;

namespace DanceStudioManager.Models
{
    public class Obecnosc
    {
        public int Id { get; set; }
        public int TancerzId { get; set; }
        public int ZajeciaId { get; set; }
        public DateTime Data { get; set; }
        public bool CzyObecny { get; set; }

        public Tancerz Tancerz { get; set; }
        public Zajecie Zajecie { get; set; }
    }
}
