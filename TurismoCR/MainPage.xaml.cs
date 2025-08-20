
using System.Net.Http.Headers;
using System.Text.Json;
using TurismoCR.Modelos;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.Maui.Controls;


namespace TurismoCR
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _http = new();

        private string url = "https://zslkgmgttwkvljundzwl.supabase.co/rest/v1/usuario";
        private string apikey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InpzbGtnbWd0dHdrdmxqdW5kendsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTM3MzQ5NTIsImV4cCI6MjA2OTMxMDk1Mn0.9Csz3hmQfjTy5SfHj0bWJ79Yp2nb9G1tvTZ36WJVCXU";

        public MainPage()
        {
            InitializeComponent();
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apikey);
            _http.DefaultRequestHeaders.Add("apikey", apikey);
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string nombre_usuario = userEntry.Text;
            string contrasena = passEntry.Text;

            if (string.IsNullOrWhiteSpace(nombre_usuario)
                || string.IsNullOrWhiteSpace(contrasena))
            {
                MensajeLabel.Text = "Complete todos los campos.";
                MensajeLabel.IsVisible = true;
                return;
            }

            var queryUrl = $"{url}?select=*&nombre_usuario=eq.{nombre_usuario}&contrasena=eq.{contrasena}";
            var response = await _http.GetAsync(queryUrl);
            var json = await response.Content.ReadAsStringAsync();

            // Optional: inspect the payload
            System.Diagnostics.Debug.WriteLine(json);

            var usuarios = JsonSerializer.Deserialize<List<Usuario>>(json);

            if (usuarios?.Count > 0)
            {
                MensajeLabel.IsVisible = false;
                await DisplayAlert("Éxito", $"Bienvenido {usuarios[0].nombre_completo}", "OK");

                await Shell.Current.GoToAsync("//Home");

            }
            else
            {
                MensajeLabel.Text = "Credenciales incorrectas.";
                MensajeLabel.IsVisible = true;
            }
        }

    }
}