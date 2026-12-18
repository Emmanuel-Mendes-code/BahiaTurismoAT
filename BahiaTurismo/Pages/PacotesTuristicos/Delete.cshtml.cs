using System;
using System.Threading.Tasks;
using BahiaTurismo.Data;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BahiaTurismo.Pages.PacotesTuristicos
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly BahiaTurismoContext _context;

        public DeleteModel(BahiaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public string? ErroExclusao { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pacote == null)
            {
                return NotFound();
            }

            PacoteTuristico = pacote;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacote = await _context.PacotesTuristicos.FindAsync(id);
            if (pacote == null)
            {
                return NotFound();
            }

            pacote.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}