using ClimaWeb.Controllers;
using ClimaWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ClimaWeb.Models
{
    //API
    public class RespuestaClima
    {
        [JsonProperty("current")] public DatosActuales Current { get; set; }
        [JsonProperty("daily")] public DatosDiarios Daily { get; set; }
    }

    public class DatosActuales
    {
        [JsonProperty("temperature_2m")] public double Temperatura { get; set; }
        [JsonProperty("relative_humidity_2m")] public int Humedad { get; set; }
        [JsonProperty("wind_speed_10m")] public double Viento { get; set; }
        [JsonProperty("weather_code")] public int Codigo { get; set; }
    }

    public class DatosDiarios
    {
        [JsonProperty("time")] public List<string> Fechas { get; set; }
        [JsonProperty("temperature_2m_max")] public List<double> Maximas { get; set; }
        [JsonProperty("temperature_2m_min")] public List<double> Minimas { get; set; }
    }

    //DATOS
    public class ClimaViewModel
    {
        public string Ciudad { get; set; }
        public List<string> Ciudades { get; set; }
        public RespuestaClima Clima { get; set; }
        public string Error { get; set; }
    }

    public static class ClimaHelper
    {
        //CONFIG CLIMAS
        public static string Descripcion(int codigo)
        {
            if (codigo == 0) return "Despejado";
            if (codigo <= 2) return "Parcialmente nublado";
            if (codigo == 3) return "Nublado";
            if (codigo <= 48) return "Niebla";
            if (codigo <= 67) return "Lluvia";
            if (codigo <= 77) return "Nieve";
            if (codigo <= 82) return "Chubascos";
            if (codigo <= 86) return "Nieve";
            return "Tormenta";
        }
    }
}
