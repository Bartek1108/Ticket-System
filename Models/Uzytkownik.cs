using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Uzytkownik
    {
        [Display(Name = "Numer Użytkownika")]
        public int ID { get; set; }
        [Display(Name = "Imię Użytkownika")]
        [MaxLength(100)]
        public string Imie_uzytkownika { get; set; }
        [Display(Name = "Nazwisko Użytkownika")]
        [MaxLength(100)]
        public string Nazwisko_uzytkownika { get; set; }
        [Display(Name = "Login Użytkownika")]
        [MaxLength(15)]
        public string Login_uzytkownika { get; set; }
        [Display(Name = "Hasło Użytkownika")]
        [MaxLength(20)]
        [DataType(DataType.Password)]
        public string Haslo_uzytkownika { get; set; }
        public virtual ICollection<Zlecenie> Zlecenia { get; set; }

    }
}
