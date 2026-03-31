using System.ComponentModel.DataAnnotations;

namespace TurCamacari.Models.EntrarModels
{
    public class EsqueciSenhaViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; } = string.Empty;
    }
}