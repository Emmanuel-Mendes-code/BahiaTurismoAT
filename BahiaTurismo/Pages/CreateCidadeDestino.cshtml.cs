using System.Collections.Generic;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class CreateCidadeDestinoModel : PageModel
    {
        public static List<CidadeDestino> CidadesCadastradas { get; } = new List<CidadeDestino>();

        [BindProperty]
        public CidadeDestino CidadeDestino { get; set; } = new CidadeDestino();

        public string? MensagemSucesso { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            CidadeDestino.Id = CidadesCadastradas.Count + 1;
            CidadeDestino.Pais.Id = CidadeDestino.Id;
            CidadeDestino.PaisDestinoId = CidadeDestino.Pais.Id;
            CidadesCadastradas.Add(CidadeDestino);

            MensagemSucesso = $"Destino '{CidadeDestino.Nome} - {CidadeDestino.Pais.Nome} ({CidadeDestino.Pais.Sigla})' cadastrado com sucesso.";
            ModelState.Clear();
            CidadeDestino = new CidadeDestino();

            return Page();
        }
    }
}