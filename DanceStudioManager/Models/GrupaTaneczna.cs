using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DanceStudioManager.Models;

namespace DanceStudioManager.Models
{
    public class GrupaTanczna
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public string? Poziom { get; set; }
    }
}
