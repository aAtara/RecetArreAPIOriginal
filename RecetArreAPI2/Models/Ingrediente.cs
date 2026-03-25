using System.ComponentModel.DataAnnotations;

namespace RecetArreAPI2.Models
{
    public class Ingrediente
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Nombre { get; set; } = string.Empty;

        public string? Notas { get; set; }

        public string? CreadoPorUsuarioId { get; set; }
        public DateTime CreadoUtc { get; set; }
    }
}