using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BahiaTurismo.Data;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BahiaTurismo.Pages.PacotesTuristicos
{
    public class IndexModel : PageModel
    {
        private readonly BahiaTurismoContext _context;

        public IndexModel(BahiaTurismoContext context)
        {
            _context = context;
        }

        public IList<PacoteTuristico> Pacotes { get; set; } = new List<PacoteTuristico>();

        public async Task OnGetAsync()
        {
            Pacotes = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .Include(p => p.Reservas)
                .OrderBy(p => p.DataInicio)
                .ToListAsync();
        }
    }
}