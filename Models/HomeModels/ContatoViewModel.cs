using System.ComponentModel.DataAnnotations;

namespace TurCamacari.Models.HomeModel
{
    public class ContatoViewModel
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O assunto é obrigatório")]
        public string Assunto { get; set; } = string.Empty;

        [Required(ErrorMessage = "A mensagem é obrigatória")]
        public string Mensagem { get; set; } = string.Empty;
    }
}