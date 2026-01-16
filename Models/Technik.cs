using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Technik
    {
        [Display(Name = "Numer Technika")]
        public int ID { get; set; }
        [Display(Name = "Imię Technika")]
        [MaxLength(100)]
        public string Imie_technika { get; set; }
        [Display(Name = "Nazwisko Technika")]
        [MaxLength(100)]
        public string Nazwisko_technika { get; set; }
        [Display(Name = "Login Technika")]
        [MaxLength(15)]
        public string Login_uzytkownika { get; set; }
        [Display(Name = "Hasło Technika")]
        [MaxLength(20)]
        [DataType(DataType.Password)]
        public string Haslo_uzytkownika { get; set; }
        public virtual Zlecenie Zlecenia { get; set; }
    }
}
