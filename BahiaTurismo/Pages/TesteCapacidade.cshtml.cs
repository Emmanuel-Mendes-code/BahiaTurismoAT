using System;
using BahiaTurismo.Models;
using BahiaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BahiaTurismo.Pages
{
    public class TesteCapacidadeModel : PageModel
    {
        private static int _reservasAtuais = 0;
        public string TituloPacote { get; } = "Pacote Salvador - Fim de Semana";
        public int CapacidadeMaxima { get; } = 3;
        public int ReservasAtuais => _reservasAtuais;
        public string? MensagemStatus { get; set; }
        public string? AlertaCapacidade { get; set; }

        public void OnGet()
        {
        }

        public void OnPostReservar()
        {
            var reserva = new Reserva
            {
                Id = _reservasAtuais + 1,
                ClienteId = 1,
                PacoteTuristicoId = 1,
                DataReserva = DateTime.Now
            };

            reserva.CapacityReached += LogService.LogToConsole;
            reserva.CapacityReached += mensagem => AlertaCapacidade = mensagem;

            int novaContagem = _reservasAtuais + 1;
            bool limiteUltrapassado = reserva.VerificarCapacidade(novaContagem, CapacidadeMaxima, TituloPacote);

            if (!limiteUltrapassado)
            {
                _reservasAtuais = novaContagem;
                MensagemStatus = $"Reserva #{_reservasAtuais} realizada com sucesso.";
            }
        }

        public void OnPostResetar()
        {
            _reservasAtuais = 0;
            MensagemStatus = "Simulação reiniciada.";
        }
    }
}