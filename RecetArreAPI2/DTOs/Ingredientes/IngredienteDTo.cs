namespace RecetArreAPI2.DTOs.Ingredientes
{
    public class IngredienteDtos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
        public DateTime CreadoUtc { get; set; }
    }

    public class IngredienteCreacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
    }

    public class IngredienteModificacionDto
    {
        public string Nombre { get; set; } = default!;
        public string? Notas { get; set; }
    }
}