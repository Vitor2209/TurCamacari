using System;
using System.Collections.Generic;

namespace TurCamacari.Models.TurCamacariModels
{
    public class TurCamacariViewModel
    {
        public string TituloSecao { get; set; } = string.Empty;

        // Eventos
        public List<EventoItem> Eventos { get; set; } = new List<EventoItem>();

        // Galeria
        public List<string> FotosGaleria { get; set; } = new List<string>();

        // Gastronomia
        public List<RestauranteItem> Restaurantes { get; set; } = new List<RestauranteItem>();
    }

    public class EventoItem
    {
        public string Nome { get; set; } = string.Empty;

        public DateTime Data { get; set; }

        public string Local { get; set; } = string.Empty;
    }

    public class RestauranteItem
    {
        public string Nome { get; set; } = string.Empty;

        public string TipoComida { get; set; } = string.Empty;

        public double Nota { get; set; }

        public string Localizacao { get; set; } = string.Empty;
    }
}