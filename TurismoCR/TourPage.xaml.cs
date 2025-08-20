using Microsoft.Maui.Controls;
using System;

namespace TurismoCR
{
    public partial class TourPage : ContentPage
    {
        public TourPage()
        {
            InitializeComponent();
        }

        private async void OnInfoSnorkelClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Tour de Snorkel", "Explora arrecifes de coral y descubre peces tropicales y tortugas marinas", "Cerrar");
        }

        private async void OnInfoCanopyClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Canopy y aventuras", "Tirolinas y senderos con vistas panorámicas del Caribe", "Cerrar");
        }

        private async void OnInfoCulturalClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Tour cultural", "Conoce la cultura afrocaribeña, música, gastronomía y artesanías locales", "Cerrar");
        }

        private async void OnInfoFaunaClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Observación de fauna", "Avista perezosos, monos, tucanes y otras especies en su hábitat natural", "Cerrar");
        }

        private async void OnReservarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Formulario_Reservar());
        }
    }
}