using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Models.ViewModels
{
    public class EstudioViewModel
    {
        [Required(ErrorMessage = "La profesión es obligatoria")]
        [Display(Name = "Profesión")]
        public int IdProf { get; set; }

        [Required(ErrorMessage = "La persona es obligatoria")]
        [Display(Name = "Persona (Cédula)")]
        public int CcPer { get; set; }

        [Display(Name = "Fecha de obtención")]
        [DataType(DataType.Date)]
        public DateTime? Fecha { get; set; }

        [StringLength(50, ErrorMessage = "La universidad no puede superar los 50 caracteres")]
        [Display(Name = "Universidad")]
        public string? Univer { get; set; }
    }
}
