using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using ClimaWeb.Models;

namespace ClimaWeb.Controllers
{
    public class ClimaController : Controller
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://api.open-meteo.com/")
        };

        private static readonly Random Azar = new Random();

        //CIUDADES TODAS RANDOM
        private static readonly Dictionary<string, string> Ciudades = new Dictionary<string, string>
        {
            { "Quito, Ecuador",           "latitude=-0.18&longitude=-78.47" },
            { "Guayaquil, Ecuador",       "latitude=-2.17&longitude=-79.92" },
            { "Bogotá, Colombia",         "latitude=4.71&longitude=-74.07" },
            { "Lima, Perú",               "latitude=-12.05&longitude=-77.04" },
            { "Buenos Aires, Argentina",  "latitude=-34.60&longitude=-58.38" },
            { "Ciudad de México, México", "latitude=19.43&longitude=-99.13" },
            { "Nueva York, EE. UU.",      "latitude=40.71&longitude=-74.01" },
            { "Madrid, España",           "latitude=40.42&longitude=-3.70" },
            { "Londres, Reino Unido",     "latitude=51.51&longitude=-0.13" },
            { "El Cairo, Egipto",         "latitude=30.04&longitude=31.24" },
            { "Tokio, Japón",             "latitude=35.68&longitude=139.69" },
            { "Sídney, Australia",        "latitude=-33.87&longitude=151.21" }
        };
        public async Task<ActionResult> Index(string ciudad = "Quito, Ecuador")
        {
            if (ciudad == "azar")
                ciudad = Ciudades.Keys.ElementAt(Azar.Next(Ciudades.Count));

            if (!Ciudades.ContainsKey(ciudad))
                ciudad = "Quito, Ecuador";

            var vm = new ClimaViewModel { Ciudad = ciudad, Ciudades = Ciudades.Keys.ToList() };

            try
            {
                string url = "v1/forecast?" + Ciudades[ciudad]
                           + "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code"
                           + "&daily=temperature_2m_max,temperature_2m_min"
                           + "&timezone=auto&forecast_days=3";

                string json = await _client.GetStringAsync(url);

                vm.Clima = JsonConvert.DeserializeObject<RespuestaClima>(json);
            }
            catch (Exception ex)
            {
                vm.Error = "No se pudo consultar la API: " + ex.Message;
            }

            return View(vm);
        }
    }
}