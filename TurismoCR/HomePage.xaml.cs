using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using System;
using System.Collections;

namespace TurismoCR
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();

            // Temporizador para cambiar las imágenes cada 6 segundos
            Device.StartTimer(TimeSpan.FromSeconds(15), () =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (caruselview.ItemsSource is IList images && images.Count > 0)
                    {
                        caruselview.Position = (caruselview.Position + 1) % images.Count;
                    }
                });
                return true; // Continuar ejecutando el timer
            });
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            DisplayAlert("Iniciar Sesión", "Has hecho clic en Iniciar Sesión", "OK");
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            DisplayAlert("Buscar", "Has hecho clic en Buscar", "OK");
        }

        private void OnMapClicked(object sender, EventArgs e)
        {
            DisplayAlert("Mapa", "Has hecho clic en Mapa", "OK");
        }

        private void OnExploreClicked(object sender, EventArgs e)
        {
            DisplayAlert("Explorar", "Has hecho clic en Explorar", "OK");
        }

        private void OnPlanClicked(object sender, EventArgs e)
        {
            DisplayAlert("Planificar", "Has hecho clic en Planificar", "OK");
        }

        private void OnDiscoverClicked(object sender, EventArgs e)
        {
            DisplayAlert("Descubrir", "Has hecho clic en Descubrir", "OK");
        }

        double lastScrollY = 0;


    }
}
