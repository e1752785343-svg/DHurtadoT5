

using DHurtadoT5.Models;

namespace DHurtadoT5.Views;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblMensaje2.Text = "";
        var personas = App.personRepository.GetAllPeople();
        ListaPersonas.ItemsSource = personas;
        lblMensaje2.Text = App.personRepository.mensaje;

    }

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        App.personRepository.AddNewPerson(txtNombre.Text);
        lblMensaje.Text = App.personRepository.mensaje;
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        lblMensaje3.Text = "";
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblMensaje3.Text = "Ingrese un ID válido para eliminar.";
                return;
            }

            int id = Convert.ToInt32(txtId.Text);
            App.personRepository.DeletePersona(id);
            lblMensaje3.Text = App.personRepository.mensaje;

            
            btnListar_Clicked(sender, e);
        }
        catch (Exception ex)
        {
            lblMensaje3.Text = "Error al eliminar: " + ex.Message;
        }

    }

    private void btnActualizar_Clicked(object sender, EventArgs e)
    {
        lblmensaje4.Text = "";
        try
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblmensaje4.Text = "Ingrese un ID válido para actualizar.";
                return;
            }

            Persona persona = new Persona
            {
                Id = Convert.ToInt32(txtId.Text),
                Nombre = txtNombre.Text
            };

            App.personRepository.UpdatePersona(persona);
            lblmensaje4.Text = App.personRepository.mensaje;

            
            btnListar_Clicked(sender, e);
        }
        catch (Exception ex)
        {
            lblmensaje4.Text = "Error al actualizar: " + ex.Message;
        }
    }
}