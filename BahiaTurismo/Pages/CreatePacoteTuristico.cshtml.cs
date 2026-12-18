using System;
using System.Collections.Generic;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        public static List<PacoteTuristico> PacotesCadastrados { get; } = new List<PacoteTuristico>();

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = new PacoteTuristico { DataInicio = DateTime.Today.AddDays(1) };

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

            PacoteTuristico.Id = PacotesCadastrados.Count + 1;
            PacotesCadastrados.Add(PacoteTuristico);

            MensagemSucesso = $"Pacote '{PacoteTuristico.Titulo}' cadastrado com sucesso.";
            ModelState.Clear();
            PacoteTuristico = new PacoteTuristico { DataInicio = DateTime.Today.AddDays(1) };

            return Page();
        }
    }
}