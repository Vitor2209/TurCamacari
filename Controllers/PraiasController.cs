using Microsoft.AspNetCore.Mvc;
using TurCamacari.Models.PraiasModels;

namespace TurCamacari.Controllers
{
    public class PraiasController : Controller
    {
        public IActionResult Index()
        {
            var praias = new List<PraiaViewModel>
            {
                new PraiaViewModel
                {
                    Nome = "Arembepe",
                    Descricao = "Praia conhecida por sua beleza natural, clima agradável e forte ligação com a cultura local.",
                    ImagemBanner = "/img/praias/arembepe.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Alta,
                    CondicaoClima = "Ensolarado",
                    Atracoes = new List<string> { "Vila Hippie", "Passeios", "Cultura local" }
                },
                new PraiaViewModel
                {
                    Nome = "BarraDoJacuipe",
                    Descricao = "Destino encantador com encontro de rio e mar, ideal para lazer e belas paisagens.",
                    ImagemBanner = "/img/praias/barra-do-jacuipe.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Media,
                    CondicaoClima = "Parcialmente nublado",
                    Atracoes = new List<string> { "Rio e mar", "Passeio de barco", "Fotografia" }
                },
                new PraiaViewModel
                {
                    Nome = "BuscaVida",
                    Descricao = "Praia tranquila e agradável, ótima para quem busca descanso e contato com a natureza.",
                    ImagemBanner = "/img/praias/busca-vida.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Alta,
                    CondicaoClima = "Ensolarado",
                    Atracoes = new List<string> { "Caminhada", "Descanso", "Paisagem natural" }
                },
                new PraiaViewModel
                {
                    Nome = "Guarajuba",
                    Descricao = "Uma das praias mais famosas de Camaçari, com ótima estrutura e mar belíssimo.",
                    ImagemBanner = "/img/praias/guarajuba.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Alta,
                    CondicaoClima = "Ensolarado",
                    Atracoes = new List<string> { "Quiosques", "Restaurantes", "Esportes aquáticos" }
                },
                new PraiaViewModel
                {
                    Nome = "Itacimirim",
                    Descricao = "Praia ideal para quem gosta de tranquilidade, natureza e piscinas naturais.",
                    ImagemBanner = "/img/praias/itacimirim.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Media,
                    CondicaoClima = "Brisa suave",
                    Atracoes = new List<string> { "Piscinas naturais", "Caminhadas", "Vista incrível" }
                },
                new PraiaViewModel
                {
                    Nome = "Jaua",
                    Descricao = "Praia popular com boa movimentação, belezas naturais e clima descontraído.",
                    ImagemBanner = "/img/praias/jaua.jpg",
                    StatusSeguranca = StatusSegurancaEnum.Media,
                    CondicaoClima = "Ensolarado",
                    Atracoes = new List<string> { "Barracas", "Surf", "Movimento turístico" }
                }
            };

            return View(praias);
        }

        public IActionResult Arembepe()
        {
            return View();
        }

        public IActionResult BarraDoJacuipe()
        {
            return View();
        }

        public IActionResult BuscaVida()
        {
            return View();
        }

        public IActionResult Guarajuba()
        {
            return View();
        }

        public IActionResult Itacimirim()
        {
            return View();
        }

        public IActionResult Jaua()
        {
            return View();
        }
    }
}