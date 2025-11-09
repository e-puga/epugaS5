using epugaS5.Modelos;

namespace epugaS5.Views;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        App.personRepo.AddNewPersona(txtPersona.Text);
        lblMensaje.Text = App.personRepo.mensaje;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        List<Persona> person = App.personRepo.GetAllPeople();
        listaPersona.ItemsSource = person;
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        var boton = sender as Button;
        var persona = boton.BindingContext as Persona;

        string nuevoNombre = await DisplayPromptAsync("Actualizar Persona",
            "Ingresa el nuevo nombre:", initialValue: persona.Name);

        if (!string.IsNullOrEmpty(nuevoNombre))
        {
            persona.Name = nuevoNombre;
            App.personRepo.UpdatePersona(persona);
            lblMensaje.Text = App.personRepo.mensaje;
        }
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        var boton = sender as Button;
        var persona = boton.BindingContext as Persona;
        
        if (persona != null) 
        {
            App.personRepo.DeletePersona(persona);
            lblMensaje.Text = App.personRepo.mensaje;
        }
    }
}