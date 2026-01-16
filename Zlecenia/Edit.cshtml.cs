using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Algorytm_Zlecenie.Data;
using Algorytm_Zlecenie.Models;

namespace Algorytm_Zlecenie.Pages.Zlecenia
{
    public class EditModel : PageModel
    {
        private readonly Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext _context;

        public EditModel(Algorytm_Zlecenie.Data.Algorytm_ZlecenieContext context)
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
           ViewData["ID"] = new SelectList(_context.Set<Historia>(), "ID", "ID");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Zlecenie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZlecenieExists(Zlecenie.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ZlecenieExists(int id)
        {
            return _context.Zlecenie.Any(e => e.ID == id);
        }
    }
}
