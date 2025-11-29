using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models
{
    [Table("Books")]
    public class Book
    {
        public int Id { get; set; }

        [Required, Display(Name = "Título")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Autor { get; set; } = string.Empty;

        [DataType(DataType.Date), Display(Name = "Lanzamiento")]
        public DateTime Lanzamiento { get; set; }

        // URL o ruta relativa a wwwroot
        public string? Portada { get; set; }

        public bool Prestado { get; set; }
    }
}
