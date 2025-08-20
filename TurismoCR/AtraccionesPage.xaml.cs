using Microsoft.Maui.Controls;

namespace TurismoCR
{
    public partial class AtraccionesPage : ContentPage
    {
        public AtraccionesPage()
        {
            InitializeComponent();
        }

        private async void OnInfoParqueCahuitaClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Parque Nacional Cahuita", "Disfrute de senderos naturales, playas paradisíacas y fauna silvestre como mapaches, monos y perezosos.", "Cerrar");
        }

        private async void OnInfoPlayaNegraClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Playa Negra", "Playa de arena volcánica negra con ambiente relajado, ideal para disfrutar del mar y atardeceres hermosos.", "Cerrar");
        }

        private async void OnInfoCulturaLocalClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Cultura local", "Sumérjase en la música calipso, gastronomía afrocaribeña y tradiciones únicas de Cahuita.", "Cerrar");
        }

        private async void OnInfoToursClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Tours en bote", "Recorra la costa y los arrecifes coralinos con guías locales expertos en historia y biodiversidad marina.", "Cerrar");
        }
        private async void OnReservarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Formulario_Atracciones());
        }

    }
}
