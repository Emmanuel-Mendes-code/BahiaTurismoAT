using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BahiaTurismo.Data;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BahiaTurismo.Pages.PacotesTuristicos
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly BahiaTurismoContext _context;

        public CreateModel(BahiaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = new PacoteTuristico { DataInicio = DateTime.Today.AddDays(1) };

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new List<int>();

        public List<CidadeDestino> CidadesDisponiveis { get; set; } = new List<CidadeDestino>();

        public async Task OnGetAsync()
        {
            CidadesDisponiveis = await _context.CidadesDestino
                .Include(c => c.Pais)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            if (DestinosSelecionados.Any())
            {
                PacoteTuristico.Destinos = await _context.CidadesDestino
                    .Where(c => DestinosSelecionados.Contains(c.Id))
                    .ToListAsync();
            }

            _context.PacotesTuristicos.Add(PacoteTuristico);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}