using System.ComponentModel.DataAnnotations;

namespace TurCamacari.Models.UsuarioModels
{
    public class UsuarioViewModel
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; } = string.Empty;

        public string? FotoPerfilUrl { get; set; }

        public int PontosConquista { get; set; }

        public bool IsPremium { get; set; }
    }
}