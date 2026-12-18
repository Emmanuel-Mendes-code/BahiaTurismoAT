using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BahiaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do pacote é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do pacote deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de início é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A capacidade máxima deve ser maior que zero.")]
        public int CapacidadeMaxima { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        public DateTime? DeletedAt { get; set; }

        public List<CidadeDestino> Destinos { get; set; } = new List<CidadeDestino>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}