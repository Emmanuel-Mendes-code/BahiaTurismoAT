using System;
using System.Collections.Generic;
using System.Linq;
using BahiaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class PacoteTuristicoDetailsModel : PageModel
    {
        private static readonly List<PacoteTuristico> PacotesPadrao = new List<PacoteTuristico>
        {
            new PacoteTuristico
            {
                Id = 1,
                Titulo = "Salvador Histórico",
                DataInicio = new DateTime(2026, 12, 20),
                CapacidadeMaxima = 20,
                Preco = 450.00m
            },
            new PacoteTuristico
            {
                Id = 2,
                Titulo = "Chapada Diamantina",
                DataInicio = new DateTime(2027, 1, 15),
                CapacidadeMaxima = 15,
                Preco = 620.00m
            },
            new PacoteTuristico
            {
                Id = 3,
                Titulo = "Morro de São Paulo",
                DataInicio = new DateTime(2027, 2, 10),
                CapacidadeMaxima = 12,
                Preco = 580.00m
            }
        };

        public PacoteTuristico? Pacote { get; set; }
        public int IdBuscado { get; set; }

        public void OnGet(int id)
        {
            IdBuscado = id;
            Pacote = CreatePacoteTuristicoModel.PacotesCadastrados.FirstOrDefault(p => p.Id == id)
                     ?? PacotesPadrao.FirstOrDefault(p => p.Id == id);
        }
    }
}