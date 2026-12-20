using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia;
using Avalonia.Styling;

namespace Restaurante;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ActualizaResumenDisponibilidad();
    }

    //Agotamos todos los platos. Botón de ventana que actúa sobre todos los platos
    private void AgotarPlatos_Click(object sender, RoutedEventArgs e)
    {
        foreach(var plato in new[] {PlatoHamburguesa, PlatoPizza, PlatoPasta, PlatoEnsalada} )
        {
            plato.Disponible = false;
        }

        //Actualizamos el resumen después de agotar todos los platos
        ActualizaResumenDisponibilidad();
    }

    //Restauramos todos los platos. Botón de ventana que actúa sobre todos los platos
    private void RestaurarPlatos_Click(object sender, RoutedEventArgs e)
    {
        foreach(var plato in new[] {PlatoHamburguesa, PlatoPizza, PlatoPasta, PlatoEnsalada} )
        {
            plato.Disponible = true;
        }

        //Actualizamos el resumen después de restaurar todos los platos
        ActualizaResumenDisponibilidad();
    }

    //Evento de disponibilidad cambiada
    private void Restaurante_DisponibilidadCambiada(object? sender, RoutedEventArgs e)
    {
        ActualizaResumenDisponibilidad();
    }

    //Actualizamos el resumen de disponibilidad
    private void ActualizaResumenDisponibilidad()
    {
        int disponibles = 0;

        foreach(var plato in new[] {PlatoHamburguesa, PlatoPizza, PlatoPasta, PlatoEnsalada} )
        {
            if (plato.Disponible == true)
            {
                disponibles++;
            }
        }

        ResumenDisponibilidad.Text = $"Platos disponibles: {disponibles} de 4";
    }

    //Cambiar a modo oscuro
    private void TemaOscuro_Changed(object? sender, RoutedEventArgs e)
    {
        if (Application.Current is { } app)
            app.RequestedThemeVariant = TemaOscuro.IsChecked == true
                ? ThemeVariant.Dark : ThemeVariant.Light;
    }

}