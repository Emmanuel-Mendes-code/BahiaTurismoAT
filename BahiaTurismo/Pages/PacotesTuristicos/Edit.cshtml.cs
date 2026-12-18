using System.Threading.Tasks;
using BahiaTurismo.Data;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace BahiaTurismo.Pages.PacotesTuristicos
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly BahiaTurismoContext _context;

        public EditModel(BahiaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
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

            PacoteTuristico = pacote;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var pacoteDb = await _context.PacotesTuristicos.FindAsync(PacoteTuristico.Id);
            if (pacoteDb == null)
            {
                return NotFound();
            }

            pacoteDb.Titulo = PacoteTuristico.Titulo;
            pacoteDb.DataInicio = PacoteTuristico.DataInicio;
            pacoteDb.CapacidadeMaxima = PacoteTuristico.CapacidadeMaxima;
            pacoteDb.Preco = PacoteTuristico.Preco;

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}