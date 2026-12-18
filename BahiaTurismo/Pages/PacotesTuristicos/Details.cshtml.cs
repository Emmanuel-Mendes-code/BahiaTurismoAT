using System.Threading.Tasks;
using BahiaTurismo.Data;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BahiaTurismo.Pages.PacotesTuristicos
{
    public class DetailsModel : PageModel
    {
        private readonly BahiaTurismoContext _context;

        public DetailsModel(BahiaTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .ThenInclude(d => d.Pais)
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pacote == null)
            {
                return NotFound();
            }

            PacoteTuristico = pacote;
            return Page();
        }
    }
}