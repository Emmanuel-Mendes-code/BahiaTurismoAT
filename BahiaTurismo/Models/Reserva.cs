using System;
using System.ComponentModel.DataAnnotations;

namespace BahiaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do cliente deve ter pelo menos 3 caracteres.")]
        public string NomeCliente { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID de cliente válido.")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID de pacote válido.")]
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }

        [Required(ErrorMessage = "A data da reserva é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataReserva { get; set; }

        public event Action<string>? CapacityReached;

        public bool VerificarCapacidade(int quantidadeDesejada, int capacidadeMaxima, string tituloPacote)
        {
            if (quantidadeDesejada > capacidadeMaxima)
            {
                CapacityReached?.Invoke($"Capacidade máxima ultrapassada para o pacote '{tituloPacote}'. Limite: {capacidadeMaxima}, tentativa de reserva nº {quantidadeDesejada}.");
                return true;
            }

            return false;
        }
    }
}