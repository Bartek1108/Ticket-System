using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Algorytm_Zlecenie.Data;
using Algorytm_Zlecenie.Models;

namespace Algorytm_Zlecenie.Pages.Uzytkownicy
{
    public class IndexModel : PageModel
    {
        private readonly Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext _context;

        public IndexModel(Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext context)
        {
            _context = context;
        }

        public IList<Uzytkownik> Uzytkownik { get;set; }

        public async Task OnGetAsync()
        {
            Uzytkownik = await _context.Uzytkownik.ToListAsync();
        }
    }
}
