using System.ComponentModel.DataAnnotations;

namespace APIPeliculas.Models.Dtos
{
    public class CategoriaDTO
    {
        public int Id { get; set; }

        [Required (ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres")]
        public string Nombre { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
