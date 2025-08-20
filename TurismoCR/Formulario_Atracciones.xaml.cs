namespace TurismoCR;
using TurismoCR.Modelos;
using System;
using System.Net.Http;
using Microsoft.Maui.Controls;
using TurismoCR.Servicios;
using Newtonsoft.Json;
using System.Text;

public partial class Formulario_Atracciones : ContentPage
{
    private Usuario usuarioActual;
    private readonly SupabaseService _supabaseService;
    private readonly HttpClient _http = new();
    private string apikey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InpzbGtnbWd0dHdrdmxqdW5kendsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTM3MzQ5NTIsImV4cCI6MjA2OTMxMDk1Mn0.9Csz3hmQfjTy5SfHj0bWJ79Yp2nb9G1tvTZ36WJVCXU";

    public Formulario_Atracciones()
    {
        InitializeComponent();
        _supabaseService = new SupabaseService();
        CargarAtracciones();
        DiaPicker.MinimumDate = DateTime.Today;
    }

    private async void CargarAtracciones()
    {
        var atracciones = await _supabaseService.GetAtraccionesAsync();
        AtraccionPicker.ItemsSource = atracciones;
        AtraccionPicker.ItemDisplayBinding = new Binding("nombre");
    }

    private async void OnValidarUsuarioClicked(object sender, EventArgs e)
    {
        string nombreUsuario = NombreEntry.Text?.Trim();
        if (string.IsNullOrEmpty(nombreUsuario))
        {
            MensajeLabel.Text = "Debe ingresar un nombre de usuario.";
            return;
        }

        usuarioActual = await _supabaseService.GetUsuarioByNombreUsuarioAsync(nombreUsuario);

        if (usuarioActual != null)
        {
            MensajeLabel.Text = $"Bienvenido {usuarioActual.nombre_completo}";
            AtraccionPicker.IsEnabled = true;
            ReservarButton.IsEnabled = true;
        }
        else
        {
            MensajeLabel.Text = "Usuario no encontrado.";
            AtraccionPicker.IsEnabled = false;
            ReservarButton.IsEnabled = false;
        }
    }
    private async void OnReservarClicked(object sender, EventArgs e)
    {
        if (usuarioActual == null || AtraccionPicker.SelectedItem == null)
        {
            MensajeLabel.Text = "Debe seleccionar un usuario válido y una atracción.";
            return;
        }

        if (DiaPicker.Date < DateTime.Today)
        {
            MensajeLabel.Text = "La fecha de la reserva no puede ser anterior a hoy.";
            return;
        }

        if (string.IsNullOrWhiteSpace(HoraEntry.Text))
        {
            MensajeLabel.Text = "Debe ingresar una hora válida.";
            return;
        }

        var atraccion = (Atraccion)AtraccionPicker.SelectedItem;

        var reserva = new
        {
            usuario_id = usuarioActual.id,
            atraccion_id = atraccion.id,
            dia = DiaPicker.Date.ToString("yyyy-MM-dd"),
            hora = HoraEntry.Text.Trim()
        };

        string json = JsonConvert.SerializeObject(reserva);

        var request = new HttpRequestMessage(HttpMethod.Post, "https://zslkgmgttwkvljundzwl.supabase.co/rest/v1/usuario_atraccion");

        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        request.Headers.Add("apikey", apikey);
        request.Headers.Add("Authorization", "Bearer " + apikey);
        request.Headers.Add("Accept", "application/json");
        request.Headers.Add("Prefer", "return=representation");

        try
        {
            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var resultado = await response.Content.ReadAsStringAsync();
                MensajeLabel.Text = "¡Reserva realizada con éxito!";
                Console.WriteLine("Registro insertado: " + resultado);
            }
            else
            {
                var errorText = await response.Content.ReadAsStringAsync();
                MensajeLabel.Text = $"Error al reservar: {response.StatusCode}";
                Console.WriteLine("Error: " + errorText);
            }
        }
        catch (Exception ex)
        {
            MensajeLabel.Text = "Error inesperado al realizar la reserva.";
            Console.WriteLine("Excepción: " + ex.Message);
        }
    }





}

