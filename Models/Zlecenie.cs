using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Algorytm_Zlecenie.Models
{
    public class Zlecenie
    {
        [Display(Name ="Zlecenie numer: ")]
        [Key]
        [ForeignKey("Historia")]
        public int ID { get; set; }
        [Display(Name = "Tytuł zlecenia: ")]
        public string Tytul_zlecenia { get; set; }
        [Display(Name = "Osoba zgłaszająca: ")]
        [MaxLength(100)]
        public string Osoba_zglaszajaca { get; set; }
        [Display(Name = "Osoba nadająca zgłoszenie: ")]
        [MaxLength(100)]
        public string Osoba_nadajaca_zgloszenie { get; set; }
        [Display(Name = "Data wprowadzenia zgłoszenia: ")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public System.DateTime Data_wprowadzenia_zgloszenia { get; set; }
        public virtual ICollection<Status> Statusy { get; set; }
        public virtual Uzytkownik Uzytkownicy { get; set; }
        public virtual ICollection<Technik> Technicy { get; set; }
        public virtual ICollection<Rozwiazanie> Rozwiazania { get; set; }
        public virtual Historia Historia { get; set; }
    }
}
