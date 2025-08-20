using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TurismoCR.Modelos;



namespace TurismoCR.Servicios
{
    public class SupabaseService
    {
        private const string ApiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InpzbGtnbWd0dHdrdmxqdW5kendsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTM3MzQ5NTIsImV4cCI6MjA2OTMxMDk1Mn0.9Csz3hmQfjTy5SfHj0bWJ79Yp2nb9G1tvTZ36WJVCXU";
        private const string UrlBase = "https://zslkgmgttwkvljundzwl.supabase.co/rest/v1/";

        private readonly HttpClient _client;

        public SupabaseService()
        {
            _client = new HttpClient { BaseAddress = new Uri(UrlBase) };
            _client.DefaultRequestHeaders.Add("apikey", ApiKey);
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + ApiKey);
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<Usuario?> LoginAsync(string nombre_usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombre_usuario) || string.IsNullOrWhiteSpace(contrasena))
                return null;


            const string tabla = "usuarios";

            var filtro = $"?select=*" +
                         $"&nombre_usuario=eq.{Uri.EscapeDataString(nombre_usuario)}" +
                         $"&contrasena=eq.{Uri.EscapeDataString(contrasena)}";

            var response = await _client.GetAsync($"{tabla}{filtro}");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);
            return usuarios?.FirstOrDefault();
        }

        public async Task<List<Atraccion>> GetAtraccionesAsync()
        {
            var response = await _client.GetAsync("atraccion");
            if (!response.IsSuccessStatusCode) return new List<Atraccion>();
            return await response.Content.ReadFromJsonAsync<List<Atraccion>>() ?? new List<Atraccion>();
        }

        public async Task<List<Tour>> GetTourAsync()
        {
            var response = await _client.GetAsync("tour");
            if (!response.IsSuccessStatusCode) return new List<Tour>();
            return await response.Content.ReadFromJsonAsync<List<Tour>>() ?? new List<Tour>();
        }
        public async Task<Usuario?> GetUsuarioByNombreUsuarioAsync(string nombreUsuario)
        {
            var response = await _client.GetAsync($"usuario?nombre_usuario=eq.{nombreUsuario}");
            if (!response.IsSuccessStatusCode) return null;
            var usuarios = await response.Content.ReadFromJsonAsync<List<Usuario>>();
            return usuarios?.FirstOrDefault();
        }

        public async Task<bool> ReservarAtraccionAsync(int usuarioId, int atraccionId, DateTime dia, string hora)
        {
            var reserva = new
            {
                usuario_id = usuarioId,
                atraccion_id = atraccionId,
                dia = dia.ToString("yyyy-MM-dd"),
                hora = hora
            };

            string json = JsonConvert.SerializeObject(reserva);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("usuario_atraccion", content);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> ReservarTourAsync(DateTime fecha, string hora, int numeroPersonas, int usuarioId, int tourId)
        {
            var reserva = new
            {
                fecha = fecha.ToString("yyyy-MM-dd"),
                hora = hora,
                numero_personas = numeroPersonas,
                usuario_id = usuarioId,
                tour_id = tourId
            };

            string json = JsonConvert.SerializeObject(reserva);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("reserva", content);
            return response.IsSuccessStatusCode;
        }


    }
}
