using System.Collections.Generic;

namespace TurCamacari.Models.HomeModel
{
    public class CentralDeAjudaViewModel
    {
        public string TermoBusca { get; set; } = string.Empty;
        public List<FaqItem> PerguntasFrequentes { get; set; } = new List<FaqItem>();
    }

    public class FaqItem
    {
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
    }
}