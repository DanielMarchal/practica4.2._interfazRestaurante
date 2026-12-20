using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Data;

namespace Restaurante;

public partial class TarjetaPlato : UserControl
{
    //Constructor
    public TarjetaPlato()
    {
        InitializeComponent();
        Actualizar();
    }

    //StyledProperty
    public static readonly StyledProperty<string> NombreProperty =
        AvaloniaProperty.Register<TarjetaPlato, string>(nameof(Nombre), "Nuevo plato");
    
    public static readonly StyledProperty<string> DescripcionProperty =
        AvaloniaProperty.Register<TarjetaPlato, string>(nameof(Descripcion), "Descripción del plato");
    
    public static readonly StyledProperty<decimal> PrecioProperty =
    AvaloniaProperty.Register<TarjetaPlato, decimal>(nameof(Precio), 0);
    
    public static readonly StyledProperty<string> ValoracionProperty =
        AvaloniaProperty.Register<TarjetaPlato, string>(nameof(Valoracion), "Valoración del plato", 
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> DisponibleProperty =
        AvaloniaProperty.Register<TarjetaPlato, bool>(nameof(Disponible), true);
    
    //Registrar evento enrutado
    public static readonly RoutedEvent<RoutedEventArgs> DisponibilidadCambiadaEvent =
        RoutedEvent.Register<TarjetaPlato, RoutedEventArgs>(nameof(DisponibilidadCambiada), RoutingStrategies.Bubble);

    //Publicar evento enrutado con add y remove
    public event EventHandler<RoutedEventArgs> DisponibilidadCambiada
    {
        add => AddHandler(DisponibilidadCambiadaEvent, value);
        remove => RemoveHandler(DisponibilidadCambiadaEvent, value);
    }

    //Propiedad publica
    public string Nombre
    {
        get => GetValue(NombreProperty);
        set => SetValue(NombreProperty, value);
    }

    public string Descripcion
    {
        get => GetValue(DescripcionProperty);
        set => SetValue(DescripcionProperty, value);
    }

    public decimal Precio
    {
        get => GetValue(PrecioProperty);
        set => SetValue(PrecioProperty, value);
    }

    public string Valoracion
    {
        get => GetValue(ValoracionProperty);
        set => SetValue(ValoracionProperty, value);
    }

    public bool Disponible
    {
        get => GetValue(DisponibleProperty);
        set => SetValue(DisponibleProperty, value);
    }

     //Método para detectar cambios
    protected override void OnPropertyChanged(
        AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);


        if (change.Property == NombreProperty ||
            change.Property == DescripcionProperty ||
            change.Property == PrecioProperty ||
            change.Property == ValoracionProperty ||
            change.Property == DisponibleProperty)
        {
            Actualizar();
        }
        

        if(change.Property == ValoracionProperty && CajaValoracion.Text != Valoracion)
        {
            CajaValoracion.Text = Valoracion;
        }
        
    }

    //Metodo para actualizar
    private void Actualizar()
    {
        TxtNombre.Text = Nombre;
        TxtDescripcion.Text = Descripcion;
        TxtPrecio.Text = Precio.ToString("0.00") + " €";
        
        if(CajaValoracion.Text != Valoracion)
        {
            CajaValoracion.Text = Valoracion;
        }

        if (Disponible)
        {
            TxtEstado.Text = "Disponible";
            BordeEstado.Background = Brushes.LightGreen;
        }
        else
        {
            TxtEstado.Text = "Agotado";
            BordeEstado.Background = Brushes.LightCoral;
            
        }
    }

    //Botón de disponibilidad
    public void BotonDisponibilidad_Click(object? sender, RoutedEventArgs e)
    {
        CambiarDisponibilidad();
        
        // Avisa hacia arriba: «he cambiado». Quien quiera, escucha. Nunca desde OnPropertyChanged.
        RaiseEvent(new RoutedEventArgs(DisponibilidadCambiadaEvent, this) );
    }

    //Cambiar disponibilidad
    public void CambiarDisponibilidad()
    {
        Disponible = !Disponible;
    }

    //Marcar como agotado
    public void MarcarAgotado()
    {
        Disponible = false;
    }

    //Caja de valoración
    private void CajaValoracion_TextChanged(object? sender, TextChangedEventArgs e)
    {
        Valoracion = CajaValoracion.Text ?? "";
    }
}