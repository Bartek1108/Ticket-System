using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Status
    {
        [Display(Name = "Numer Statusu")]
        public int ID { get; set; }
        [Display(Name = "Status")]
        public string Tytul_statusu { get; set; }
        public virtual Zlecenie Zlecenia { get; set; }

    }
}
