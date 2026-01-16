using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Historia
    {
        [Display(Name = "Numer historii zlecenia")]
        public int ID { get; set; }
        [Display(Name = "Historia zlecenia")]
        public string Historia_zlecenia { get; set; }
        public virtual Zlecenie Zlecenie { get; set; }
    }
}
