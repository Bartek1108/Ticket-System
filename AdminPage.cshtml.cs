using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Algorytm_Zlecenie.Pages
{
    public class AdminPageModel : PageModel
    {
        private readonly ILogger<AdminPageModel> _logger;

        public AdminPageModel(ILogger<AdminPageModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}
