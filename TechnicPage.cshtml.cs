using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Algorytm_Zlecenie.Pages
{
    public class TechnicPageModel : PageModel
    {
        private readonly ILogger<TechnicPageModel> _logger;

        public TechnicPageModel(ILogger<TechnicPageModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}
