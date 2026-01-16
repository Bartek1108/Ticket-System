using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Rozwiazanie
    {
        [Display(Name = "Numer rozwiązania")]
        public int ID { get; set; }
        [Display(Name = "Rozwiązanie")]
        public string Tytul_rozwiazania { get; set; }
        public virtual Zlecenie Zlecenia { get; set; }
    }
}
