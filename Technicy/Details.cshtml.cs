using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Algorytm_Zlecenie.Data;
using Algorytm_Zlecenie.Models;

namespace Algorytm_Zlecenie.Pages.Technicy
{
    public class DetailsModel : PageModel
    {
        private readonly Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext _context;

        public DetailsModel(Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext context)
        {
            _context = context;
        }

        public Technik Technik { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Technik = await _context.Technik.FirstOrDefaultAsync(m => m.ID == id);

            if (Technik == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
