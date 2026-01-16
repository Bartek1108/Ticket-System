using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Algorytm_Zlecenie.Pages
{
    public class TechnicLogModel : PageModel
    {
        private readonly ILogger<TechnicLogModel> _logger;

        public TechnicLogModel(ILogger<TechnicLogModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}
