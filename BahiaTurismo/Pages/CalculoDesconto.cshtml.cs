using System.ComponentModel.DataAnnotations;
using BahiaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class CalculoDescontoModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Informe o preço da diária.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal? PrecoDiaria { get; set; }

        public decimal? PrecoComDesconto { get; set; }
        public decimal? ValorDesconto { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid || !PrecoDiaria.HasValue)
            {
                return;
            }

            CalculateDelegate calcularDesconto = DescontoService.AplicarDescontoDezPorCento;

            PrecoComDesconto = calcularDesconto(PrecoDiaria.Value);
            ValorDesconto = PrecoDiaria.Value - PrecoComDesconto.Value;
        }
    }
}