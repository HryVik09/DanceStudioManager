using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;

namespace DanceStudioManager.Models
{
    public class Zajecie
    {
        public int Id { get; set; }
        public int GrupaTanecznaId { get; set; }
        public string DzienTygodnia { get; set; }
        public TimeSpan Godzina { get; set; }
        public string? Sala { get; set; }

        public GrupaTanczna GrupaTaneczna { get; set; }
    }
}
