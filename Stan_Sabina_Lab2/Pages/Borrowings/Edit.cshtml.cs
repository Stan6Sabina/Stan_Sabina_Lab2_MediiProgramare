using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stan_Sabina_Lab2.Data;
using Stan_Sabina_Lab2.Models;

namespace Stan_Sabina_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Stan_Sabina_Lab2.Data.Stan_Sabina_Lab2Context _context;

        public EditModel(Stan_Sabina_Lab2.Data.Stan_Sabina_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        private void PopulateSelectLists(int? selectedMemberId = null, int? selectedBookId = null)
        {
            var bookList = _context.Book
                .Include(b => b.Author)
                .Select(x => new
                {
                    x.ID,
                    BookFullName = x.Title + " - " + x.Author.AuthorName
                });
            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName", selectedBookId);
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName", selectedMemberId);
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing =  await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            if (borrowing == null)
            {
                return NotFound();
            }
            Borrowing = borrowing;
            PopulateSelectLists(Borrowing.MemberID, Borrowing.BookID);
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lists so the dropdowns display names when redisplaying the form
                PopulateSelectLists(Borrowing.MemberID, Borrowing.BookID);
                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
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

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}
