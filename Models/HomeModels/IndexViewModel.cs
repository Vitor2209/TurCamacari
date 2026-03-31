using System.Collections.Generic;
using TurCamacari.Models.PraiasModels;

namespace TurCamacari.Models.HomeModel
{
    public class IndexViewModel
    {
        public CardSimplesViewModel SobreNos { get; set; } = new CardSimplesViewModel();
        public ContatoViewModel Contato { get; set; } = new ContatoViewModel();
        public CentralDeAjudaViewModel CentralDeAjuda { get; set; } = new CentralDeAjudaViewModel();

        public List<PraiaViewModel> Praias { get; set; } = new List<PraiaViewModel>();
        public List<CardSimplesViewModel> PontosTuristicos { get; set; } = new List<CardSimplesViewModel>();
        public List<CardIconeViewModel> Rotas { get; set; } = new List<CardIconeViewModel>();
        public List<CardSimplesViewModel> Destaques { get; set; } = new List<CardSimplesViewModel>();
        public List<DepoimentoViewModel> Depoimentos { get; set; } = new List<DepoimentoViewModel>();
    }

    public class CardIconeViewModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Icone { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }

    public class DepoimentoViewModel
    {
        public string Nome { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
    }
}