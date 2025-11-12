using otacoSS5.Modelos;

namespace otacoSS5.Vistas;

public partial class vPersona : ContentPage
{
    public vPersona()
    {
        InitializeComponent();
    }

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        App.personRepo.AddNewPerson(txtPersona.Text);
        lblMensaje.Text = App.personRepo.mensaje;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        List<Persona> person = App.personRepo.GetAllPeople();
        listaPersonas.ItemsSource = person;
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        int id = (int)boton.CommandParameter;

        App.personRepo.DeletePerson(id);
        lblMensaje.Text = "Persona eliminada correctamente.";
        RefrescarLista();
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        int id = (int)boton.CommandParameter;

        string nuevoNombre = await DisplayPromptAsync("Actualizar", "Ingrese el nuevo nombre:");

        if (!string.IsNullOrWhiteSpace(nuevoNombre))
        {
            App.personRepo.UpdatePerson(id, nuevoNombre);
            lblMensaje.Text = "Persona actualizada correctamente.";
            RefrescarLista();
        }
    }

    private void RefrescarLista()
    {
        List<Persona> personas = App.personRepo.GetAllPeople();
        listaPersonas.ItemsSource = null;
        listaPersonas.ItemsSource = personas;
    }
}