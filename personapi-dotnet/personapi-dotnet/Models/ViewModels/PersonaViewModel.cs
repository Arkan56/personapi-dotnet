using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Models.ViewModels
{
    public class PersonaViewModel
    {
        [Required]
        [Display(Name = "Cédula")]
        public int Cc { get; set; }
        [Required]
        public string Nombre { get; set; } = null!;
        [Required]

        public string Apellido { get; set; } = null!;
        [Required]

        public string Genero { get; set; } = null!;
        [Required]

        public int? Edad { get; set; }  
    }
}
