using System.ComponentModel.DataAnnotations;

namespace RecetArreAPI2.Models
{
    public class Receta
    {
        public int Id { get; set; }
        [Required]
        [StringLength(128, MinimumLength = 3)]
        public string Titulo { get; set; }
        [StringLength(100)]

        public string? Descripcion { get; set; }

        [Required]
        public string Instrucciones { get; set; }

        [Range(0, 24 * 60)] // El tiempo de cocción no puede ser negativo ni exceder las 24 horas (1440 minutos)
        public int TiempoCoccionMinutos { get; set; }

        [Range(0, 1000)] // La cantidad de porciones no puede ser negativa ni excesivamente alta

        public int Porciones { get; set; }

        public bool EstaPublicado { get; set; } 

        public DateTime CreadoUtc { get; set; } = DateTime.UtcNow;

        public DateTime ModificadoUtc { get; set; } = DateTime.UtcNow;

        [Required]

        public string AutorId { get; set; }

        //Propiedades de navegación

        public ApplicationUser Autor { get; set; }
        //TODO: Investigar hasset para evitar duplicados en la tabla intermedia entre Receta y Categoria

        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public ICollection<Ingrediente> Ingredientes { get; set; } = new List<Ingrediente>();

        //TODO: Navegacion

    }
}