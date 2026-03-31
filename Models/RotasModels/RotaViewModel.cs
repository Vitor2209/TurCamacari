using System.Collections.Generic;

namespace TurCamacari.Models.RotasModels
{
    public class RotaViewModel
    {
        public string TituloPagina { get; set; } = string.Empty;

        public string Origem { get; set; } = string.Empty;

        public string Destino { get; set; } = string.Empty;

        public TimeSpan TempoEstimado { get; set; }

        public double DistanciaKm { get; set; }

        // Lista de paradas
        public List<string> PontosDeParada { get; set; } = new List<string>();

        // Link do mapa
        public string UrlMapaIntegrado { get; set; } = string.Empty;
    }
}