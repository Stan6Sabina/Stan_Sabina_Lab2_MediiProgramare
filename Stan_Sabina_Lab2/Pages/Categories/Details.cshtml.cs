using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stan_Sabina_Lab2.Data;
using Stan_Sabina_Lab2.Models;

namespace Stan_Sabina_Lab2.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Stan_Sabina_Lab2.Data.Stan_Sabina_Lab2Context _context;

        public DetailsModel(Stan_Sabina_Lab2.Data.Stan_Sabina_Lab2Context context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;
        public List<Book> Books { get; set; }
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category
                .Include(c => c.BookCategories)
                .ThenInclude(bc => bc.Book)
                .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }

            Books = Category.BookCategories?
                .Select(bc => bc.Book)
                .ToList() ?? new List<Book>();
            return Page();
        }
    }
}
