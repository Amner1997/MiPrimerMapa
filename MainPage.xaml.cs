using Microsoft.Maui.Controls.Maps;   // aqui vive la clase Pin
using Microsoft.Maui.Maps;            // aqui viven MapSpan y Distance
namespace MiPrimerMapa;

public partial class MainPage : ContentPage
{
    // Punto fijo que mostraremos. Estas coordenadas son un EJEMPLO (centro de Tegucigalpa):
    // cambialas por las reales (en Google Maps: clic derecho en el lugar > copiar coordenadas)
    private readonly Location puntoUth = new Location(14.0723, -87.1921);

    
    public MainPage()
    {
        InitializeComponent();
        ObtenerUbicacion();
        
                              // al abrir, vemos un radio de 5 km
    }

    private async void ObtenerUbicacion(){
        var peticion = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
        Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

        // Creamos el pin (la chincheta) con su titulo y su posicion
        var pin = new Pin
        {
            Label = "UTH",                  // titulo que aparece al tocar el pin
            Address = "Tegucigalpa",        // texto secundario
            Location = ubicacion,            // donde se dibuja
            Type = PinType.Place            // tipo de icono
        };

        mapa.Pins.Add(pin);                 // lo agregamos a la lista de pines del mapa
        MirarPunto(5);
    }


    // Metodo pequeno que reutilizan los dos botones
    private void MirarPunto(double kilometros)
    {
        // Centro + radio = la zona que el mapa mostrara.
        // Radio chico = mas zoom. Radio grande = se ve mas ciudad.
        mapa.MoveToRegion(MapSpan.FromCenterAndRadius(puntoUth,
                                                      Distance.FromKilometers(kilometros)));
    }
    private void OnAcercarClicked(object sender, EventArgs e) => MirarPunto(1);
    private void OnAlejarClicked(object sender, EventArgs e) => MirarPunto(5);

}