using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Models.ViewModels
{
    public class TelefonoViewModel
    {
        [Required(ErrorMessage = "El número es obligatorio")]
        [Display(Name = "Número")]
        public string Num { get; set; } = null!;

        [Required(ErrorMessage = "El operador es obligatorio")]
        [Display(Name = "Operador")]
        public string Oper { get; set; } = null!;

        [Required(ErrorMessage = "Debe seleccionar un dueño")]
        [Display(Name = "Dueño (Cédula)")]
        public int Duenio { get; set; }
    }
}
