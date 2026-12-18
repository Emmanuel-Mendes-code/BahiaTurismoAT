using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BahiaTurismo.Models
{
    public class PaisDestino
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do país é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome do país deve ter entre 2 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A sigla do país é obrigatória.")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "A sigla deve ter entre 2 e 3 caracteres.")]
        public string Sigla { get; set; } = string.Empty;

        public List<CidadeDestino> Cidades { get; set; } = new List<CidadeDestino>();
    }
}