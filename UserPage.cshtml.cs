using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Algorytm_Zlecenie.Pages
{
    public class UserPageModel : PageModel
    {
        private readonly ILogger<UserPageModel> _logger;

        public UserPageModel(ILogger<UserPageModel> logger)
        {
            _logger = logger;
        }
        public void OnGet()
        {
        }
    }
}
