using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Stan_Sabina_Lab2.Pages.Roles
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public IndexModel(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public IList<IdentityRole> Roles { get; private set; } = new List<IdentityRole>();

        public async Task OnGetAsync()
        {
            // This reads from the AspNetRoles table via Identity RoleManager
            Roles = await _roleManager.Roles.ToListAsync();
        }
    }
}
