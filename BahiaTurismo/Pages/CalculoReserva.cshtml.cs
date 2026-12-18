using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class CalculoReservaModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Informe o tamanho do pacote (diárias).")]
        [Range(1, 365, ErrorMessage = "O número de diárias deve ser entre 1 e 365.")]
        public int? NumeroDiarias { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Informe o valor da diária.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da diária deve ser maior que zero.")]
        public decimal? ValorDiaria { get; set; }

        public decimal? ValorTotal { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid || !NumeroDiarias.HasValue || !ValorDiaria.HasValue)
            {
                return;
            }

            int valorDiariaEmCentavos = (int)Math.Round(ValorDiaria.Value * 100);
            Func<int, int, decimal> calcularTotalReserva = (diarias, centavos) => ((decimal)diarias * centavos) / 100m;

            ValorTotal = calcularTotalReserva(NumeroDiarias.Value, valorDiariaEmCentavos);
        }
    }
}