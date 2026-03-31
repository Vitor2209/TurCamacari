using Microsoft.AspNetCore.Mvc;
using TurCamacari.Models.HomeModel;
using TurCamacari.Models.PraiasModels;

namespace TurCamacari.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new IndexViewModel
            {
                Praias = new List<PraiaViewModel>
                {
                    new PraiaViewModel
                    {
                        Nome = "Guarajuba",
                        Descricao = "Praia conhecida pelas águas tranquilas, boa estrutura e ambiente ideal para famílias e visitantes que querem relaxar com conforto.",
                        ImagemBanner = "https://3ad77b72.delivery.rocketcdn.me/wp-content/uploads/2018/07/Praia-de-Guarajuba-na-Bahia.jpg",
                        StatusSeguranca = StatusSegurancaEnum.Alta,
                        CondicaoClima = "Ensolarado",
                        Atracoes = new List<string> { "Banho de mar", "Passeio em família", "Orla agradável" }
                    },
                    new PraiaViewModel
                    {
                        Nome = "Arembepe",
                        Descricao = "Destino marcante de Camaçari, com forte identidade cultural, paisagens naturais e clima acolhedor.",
                        ImagemBanner = "https://images.trvl-media.com/place/6186980/d6321865-15c9-4abe-885f-10977111eb5a.jpg",
                        StatusSeguranca = StatusSegurancaEnum.Media,
                        CondicaoClima = "Parcialmente nublado",
                        Atracoes = new List<string> { "Cultura local", "Paisagens naturais", "Passeio turístico" }
                    },
                    new PraiaViewModel
                    {
                        Nome = "Jauá",
                        Descricao = "Praia bastante visitada, com ambiente agradável, boa paisagem e opções de lazer.",
                        ImagemBanner = "https://i.ytimg.com/vi/VxVg996FZ9Q/maxresdefault.jpg",
                        StatusSeguranca = StatusSegurancaEnum.Media,
                        CondicaoClima = "Ensolarado",
                        Atracoes = new List<string> { "Lazer", "Descanso", "Passeio em grupo" }
                    },
                    new PraiaViewModel
                    {
                        Nome = "Barra do Jacuípe",
                        Descricao = "Um dos cenários mais bonitos da região, conhecido pelo encontro do rio com o mar e por vistas marcantes.",
                        ImagemBanner = "https://barradojacuipe.com.br/wp-content/uploads/2023/04/barradojacuipe-1024x578.png.webp",
                        StatusSeguranca = StatusSegurancaEnum.Alta,
                        CondicaoClima = "Ensolarado",
                        Atracoes = new List<string> { "Fotos", "Natureza", "Vista panorâmica" }
                    }
                },

                PontosTuristicos = new List<CardSimplesViewModel>
                {
                    new CardSimplesViewModel
                {
                    Nome = "Aldeia Hippie de Arembepe",
                    Imagem = "https://s2-g1.glbimg.com/jeS0WX_AUQpm39EStOIbIIyRfN0=/0x0:4032x2634/1008x0/smart/filters:strip_icc()/i.s3.glbimg.com/v1/AUTH_59edd422c0c84a879bd37670ae4f538a/internal_photos/bs/2019/q/5/hJouE1TFuR3iMrjDKxrQ/img-6913.jpg",
                    Descricao = "Local histórico com forte cultura alternativa, conhecido pelo artesanato, estilo de vida simples e contato direto com a natureza."
                },

                new CardSimplesViewModel
                {
                    Nome = "Projeto Tamar (Arembepe)",
                    Imagem = "https://www.tamar.org.br/fotos/DN09_C_703.jpg",
                    Descricao = "Centro de preservação das tartarugas marinhas, com atividades educativas, tanques de observação e experiência ideal para toda a família."
                },

                new CardSimplesViewModel
                {
                    Nome = "Vila de Abrantes (Centro Histórico)",
                    Imagem = "https://dynamic-media-cdn.tripadvisor.com/media/photo-o/16/31/ee/a0/paroquia-do-divino-espirito.jpg?w=600&h=-1&s=1",
                    Descricao = "Região histórica com construções coloniais e igrejas antigas, perfeita para quem busca cultura, tranquilidade e arquitetura tradicional."
                },

                new CardSimplesViewModel
                {
                    Nome = "Fazenda Boaventura (turismo rural)",
                    Imagem = "https://www.fazendaboaventura.com.br/img/fotos/fazenda-3.jpg",
                    Descricao = "Espaço de turismo rural com atividades ao ar livre, contato com animais e experiências culturais ligadas à vida no campo."
                }
                                },

                Rotas = new List<CardIconeViewModel>
                {
                    new CardIconeViewModel
                    {
                        Nome = "Litoral em Destaque",
                        Icone = "fa-solid fa-route",
                        Descricao = "Sugestão de percurso para quem deseja conhecer praias em sequência e aproveitar diferentes cenários da região."
                    },
                    new CardIconeViewModel
                    {
                        Nome = "Passeio de Um Dia",
                        Icone = "fa-solid fa-map-location-dot",
                        Descricao = "Opção para visitantes que querem explorar pontos conhecidos de forma prática, organizada e leve."
                    },
                    new CardIconeViewModel
                    {
                        Nome = "Turismo e Relax",
                        Icone = "fa-solid fa-car-side",
                        Descricao = "Rota ideal para quem busca uma combinação entre deslocamento leve, paisagens bonitas e descanso."
                    }
                },

                Destaques = new List<CardSimplesViewModel>
                {
                    new CardSimplesViewModel
                    {
                        Nome = "Locais Mais Visitados",
                        Imagem = "/img/destaques/locais-mais-visitados.jpg",
                        Descricao = "Veja os pontos e praias mais procurados por turistas e moradores, com opções para descanso, lazer, cultura e passeios em família."
                    },
                    new CardSimplesViewModel
                    {
                        Nome = "Roteiros Turísticos",
                        Imagem = "/img/destaques/roteiros-turisticos.jpg",
                        Descricao = "Organize melhor sua experiência em Camaçari com sugestões de roteiros, combinando praias, gastronomia, lazer e atrações locais."
                    },
                    new CardSimplesViewModel
                    {
                        Nome = "Experiências Locais",
                        Imagem = "/img/destaques/experiencias-locais.jpg",
                        Descricao = "Conheça vivências que valorizam a cultura regional, os sabores locais, os espaços naturais e a identidade turística de Camaçari."
                    }
                },

                Depoimentos = new List<DepoimentoViewModel>
                {
                    new DepoimentoViewModel
                    {
                        Nome = "Mariana S.",
                        Texto = "O portal ficou muito útil para planejar o passeio. As informações estão organizadas e ajudam bastante quem visita Camaçari."
                    },
                    new DepoimentoViewModel
                    {
                        Nome = "Carlos A.",
                        Texto = "Gostei muito da parte das praias e das rotas. A navegação ficou simples e bonita, com tudo bem mais fácil de encontrar."
                    },
                    new DepoimentoViewModel
                    {
                        Nome = "Juliana R.",
                        Texto = "A experiência ficou ótima. Dá vontade de continuar explorando o site, porque ele está limpo, agradável e bem apresentado."
                    }
                }
            };

            return View(model);
        }

        public IActionResult SobreNos()
        {
            return View();
        }

        public IActionResult Contato()
        {
            return View();
        }

        public IActionResult CentralDeAjuda()
        {
            return View();
        }
    }
}