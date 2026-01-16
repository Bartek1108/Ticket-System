using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Algorytm_Zlecenie.Data;
using Algorytm_Zlecenie.Models;

namespace Algorytm_Zlecenie.Pages.Zlecenia
{
    public class DeleteModel : PageModel
    {
        private readonly Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext _context;

        public DeleteModel(Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Zlecenie Zlecenie { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Zlecenie = await _context.Zlecenie
                .Include(z => z.Historia).FirstOrDefaultAsync(m => m.ID == id);

            if (Zlecenie == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Zlecenie = await _context.Zlecenie.FindAsync(id);

            if (Zlecenie != null)
            {
                _context.Zlecenie.Remove(Zlecenie);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
