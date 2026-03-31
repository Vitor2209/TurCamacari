using System.Collections.Generic;

namespace TurCamacari.Models.PraiasModels
{
    public class PraiaViewModel
    {
        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string ImagemBanner { get; set; } = string.Empty;

        public StatusSegurancaEnum StatusSeguranca { get; set; }

        public string CondicaoClima { get; set; } = string.Empty;

        public List<string> Atracoes { get; set; } = new List<string>();
    }

    public enum StatusSegurancaEnum
    {
        Alta,
        Media,
        Baixa
    }
}