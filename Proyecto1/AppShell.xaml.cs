using Proyecto1.Views;

namespace Proyecto1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("Principal", typeof(Views.PrincipalPage));
        Routing.RegisterRoute("Lista", typeof(Views.ListaPage));
        Routing.RegisterRoute("Formulario", typeof(Views.FormularioPage));
        Routing.RegisterRoute("Personas", typeof(PersonasPage));
    }
}