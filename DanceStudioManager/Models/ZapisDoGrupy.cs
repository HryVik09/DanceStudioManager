using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;

namespace DanceStudioManager.Models
{
    public class ZapisDoGrupy
    {
        public int Id { get; set; }
        public int TancerzId { get; set; }
        public int GrupaTanecznaId { get; set; }
        public DateTime DataZapisu { get; set; }

        public Tancerz Tancerz { get; set; }
        public GrupaTanczna GrupaTaneczna { get; set; }
    }
}
