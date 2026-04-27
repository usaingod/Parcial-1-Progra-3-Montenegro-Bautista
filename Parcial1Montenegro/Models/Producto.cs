using System.ComponentModel.DataAnnotations;

namespace Parcial1Montenegro.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre es obligatorio")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "Categoría es obligatoria")]
        public string Categoria { get; set; } = "";

        [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria")]
        public string Marca { get; set; } = "";

        public bool Favorito { get; set; }
    }
}
