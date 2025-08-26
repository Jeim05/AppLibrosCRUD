using System.ComponentModel.DataAnnotations;

namespace AppLibrosCRUD.Models
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La descripción es obligatorio")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio")]
        public string Autor { get; set; }

        [Required(ErrorMessage = "La cantidad de páginas es obligatoria")]
        public int Paginas { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        public int Precio { get; set; }

        public DateTime Fecha { get; set; }
    }
}
