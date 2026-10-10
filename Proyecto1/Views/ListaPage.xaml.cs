using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

[QueryProperty(nameof(Tipo), "tipo")]
public partial class ListaPage : ContentPage
{
    private string tipo = "Prestamo";

    public string Tipo
    {
        get => tipo;

        set
        {
            tipo = value;

            if (Handler != null)
            {
                CargarObjetos();
            }
        }
    }

    public ListaPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        CargarObjetos();
    }

    private void CargarObjetos()
    {
        if (ContenedorObjetos == null)
            return;

        // Limpiar lista antes de volver a cargar
        ContenedorObjetos.Children.Clear();

        bool esIntercambio =
            Tipo.Equals("Intercambio",
                StringComparison.OrdinalIgnoreCase);

        // Cambiar títulos
        if (esIntercambio)
        {
            Title = "Intercambios";

            TituloLista.Text = "🔄 Mis intercambios";

            SubtituloLista.Text =
                "Objetos disponibles para intercambio";

            IconoVacio.Text = "🔄";
        }
        else
        {
            Title = "Préstamos";

            TituloLista.Text = "📦 Mis préstamos";

            SubtituloLista.Text =
                "Objetos disponibles para préstamo";

            IconoVacio.Text = "📦";
        }

        // Buscar solamente los objetos del tipo seleccionado
        var objetos = DatosObjetos.Objetos
            .Where(o =>
                o.Tipo.Equals(
                    Tipo,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Si no existen objetos
        if (objetos.Count == 0)
        {
            MensajeVacio.IsVisible = true;
            return;
        }

        MensajeVacio.IsVisible = false;

        // Crear una tarjeta por cada objeto
        foreach (ObjetoItem objeto in objetos)
        {
            AgregarTarjeta(objeto, esIntercambio);
        }
    }

    private void AgregarTarjeta(
        ObjetoItem objeto,
        bool esIntercambio)
    {
        // Icono
        Label icono = new Label
        {
            Text = esIntercambio ? "🔄" : "📦",
            FontSize = 35,
            VerticalOptions = LayoutOptions.Center
        };

        // Nombre
        Label nombre = new Label
        {
            Text = objeto.Nombre,
            FontSize = 19,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Black
        };

        // Descripción
        Label descripcion = new Label
        {
            Text = objeto.Descripcion,
            FontSize = 14,
            TextColor = Colors.DimGray
        };

        // Tipo
        Label estado = new Label
        {
            Text = esIntercambio
                ? "🔄 INTERCAMBIO"
                : "📦 PRÉSTAMO",

            FontSize = 12,
            FontAttributes = FontAttributes.Bold,

            TextColor = esIntercambio
                ? Colors.DarkOrange
                : Colors.RoyalBlue
        };

        VerticalStackLayout informacion =
            new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                {
                    nombre,
                    descripcion,
                    estado
                }
            };

        Grid contenido = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition
                {
                    Width = new GridLength(60)
                },

                new ColumnDefinition
                {
                    Width = GridLength.Star
                }
            },

            ColumnSpacing = 12
        };

        contenido.Add(icono, 0, 0);
        contenido.Add(informacion, 1, 0);

        Border tarjeta = new Border
        {
            Padding = 18,
            BackgroundColor = Colors.White,

            Stroke = Color.FromArgb("#E2E8F0"),

            StrokeThickness = 1,

            Content = contenido
        };

        ContenedorObjetos.Children.Add(tarjeta);
    }
}