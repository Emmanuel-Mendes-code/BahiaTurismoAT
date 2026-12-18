using System;
using System.Collections.Generic;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class CreateReservaModel : PageModel
    {
        public static List<Reserva> ReservasCadastradas { get; } = new List<Reserva>();

        [BindProperty]
        public Reserva Reserva { get; set; } = new Reserva { DataReserva = DateTime.Today };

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

            Reserva.Id = ReservasCadastradas.Count + 1;
            ReservasCadastradas.Add(Reserva);

            MensagemSucesso = $"Reserva #{Reserva.Id} para {Reserva.NomeCliente} cadastrada com sucesso.";
            ModelState.Clear();
            Reserva = new Reserva { DataReserva = DateTime.Today };

            return Page();
        }
    }
}