namespace TurismoCR;
using TurismoCR.Modelos;
using System;
using System.Net.Http;
using Microsoft.Maui.Controls;
using TurismoCR.Servicios;
using Newtonsoft.Json;
using System.Text;

public partial class Formulario_Reservar : ContentPage
{
    private Usuario usuarioActual;
    private readonly SupabaseService _supabaseService;
    private readonly HttpClient _http = new();
    private string apikey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InpzbGtnbWd0dHdrdmxqdW5kendsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTM3MzQ5NTIsImV4cCI6MjA2OTMxMDk1Mn0.9Csz3hmQfjTy5SfHj0bWJ79Yp2nb9G1tvTZ36WJVCXU";

    public Formulario_Reservar()
    {
        InitializeComponent();
        _supabaseService = new SupabaseService();
        CargarTours();
        DiaPicker.MinimumDate = DateTime.Today;
    }


    private async void CargarTours()
    {
        var tour = await _supabaseService.GetTourAsync();
        TourPicker.ItemsSource = tour;
        TourPicker.ItemDisplayBinding = new Binding("nombre");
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
            TourPicker.IsEnabled = true;
            ReservarButton.IsEnabled = true;
        }
        else
        {
            MensajeLabel.Text = "Usuario no encontrado.";
            TourPicker.IsEnabled = false;
            ReservarButton.IsEnabled = false;
        }
    }

    private async void OnReservarTourClicked(object sender, EventArgs e)
    {
        if (usuarioActual == null || TourPicker.SelectedItem == null)
        {
            MensajeLabel.Text = "Debe seleccionar un usuario válido y un tour.";
            return;
        }

        if (DiaPicker.Date < DateTime.Today)
        {
            MensajeLabel.Text = "La fecha no puede ser anterior a hoy.";
            return;
        }

        if (string.IsNullOrWhiteSpace(HoraEntry.Text) || string.IsNullOrWhiteSpace(PersonasEntry.Text))
        {
            MensajeLabel.Text = "Debe ingresar la hora y el número de personas.";
            return;
        }

        if (!int.TryParse(PersonasEntry.Text, out int numeroPersonas) || numeroPersonas <= 0)
        {
            MensajeLabel.Text = "Número de personas inválido.";
            return;
        }

        var tour = (Tour)TourPicker.SelectedItem;

        bool exito = await _supabaseService.ReservarTourAsync(
            DiaPicker.Date,
            HoraEntry.Text.Trim(),
            numeroPersonas,
            usuarioActual.id,
            tour.id
        );

        MensajeLabel.Text = exito ? "¡Reserva de tour realizada con éxito!" : "Error al realizar la reserva.";
    }

}