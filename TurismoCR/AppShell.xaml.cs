namespace TurismoCR
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("login", typeof(MainPage));
            Routing.RegisterRoute("Home", typeof(HomePage));
            Routing.RegisterRoute("Busqueda", typeof(BusquedaPage));
            Routing.RegisterRoute("Atracciones", typeof(AtraccionesPage));
            Routing.RegisterRoute("Tour", typeof(TourPage));
            Routing.RegisterRoute("Hospedaje", typeof(HospedajePage));
            Routing.RegisterRoute("Mapa", typeof(MapaPage));

          
        }
    }
}
