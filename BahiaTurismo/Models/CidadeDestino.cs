using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BahiaTurismo.Models
{
    public class CidadeDestino
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome da cidade deve ter pelo menos 3 caracteres.")]
        [StringLength(100, ErrorMessage = "O nome da cidade deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        public int PaisDestinoId { get; set; }

        [Required]
        public PaisDestino Pais { get; set; } = new PaisDestino();

        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new List<PacoteTuristico>();
    }
}