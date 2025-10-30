using System.Text.RegularExpressions;

namespace ARodriguezTallerS3.Views;

public partial class vPrincipal : ContentPage
{
	public vPrincipal()
	{
		InitializeComponent();
	}

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // Validaciones
        if (pickerTipo.SelectedItem == null)
        {
            await DisplayAlert("Error", "Seleccione el tipo de identificación.", "OK");
            return;
        }

        string tipo = pickerTipo.SelectedItem.ToString();
        string identificacion = entryIdentificacion.Text?.Trim() ?? "";

        if (tipo == "CI" && !Regex.IsMatch(identificacion, @"^\d{10}$"))
        {
            await DisplayAlert("Error", "La cédula debe tener 10 números.", "OK");
            return;
        }

        if (tipo == "RUC" && !Regex.IsMatch(identificacion, @"^\d{13}$"))
        {
            await DisplayAlert("Error", "El RUC debe tener 13 números.", "OK");
            return;
        }

        if (!Regex.IsMatch(entryNombres.Text ?? "", @"^[a-zA-Z\s]+$"))
        {
            await DisplayAlert("Error", "Los nombres deben contener solo letras.", "OK");
            return;
        }

        if (!Regex.IsMatch(entryApellidos.Text ?? "", @"^[a-zA-Z\s]+$"))
        {
            await DisplayAlert("Error", "Los apellidos deben contener solo letras.", "OK");
            return;
        }

        if (!Regex.IsMatch(entryCorreo.Text ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            await DisplayAlert("Error", "Ingrese un correo válido.", "OK");
            return;
        }

        if (!decimal.TryParse(entrySalario.Text, out decimal salario))
        {
            await DisplayAlert("Error", "Ingrese un salario válido.", "OK");
            return;
        }

        // Pasar datos directamente a la siguiente vista
        await Navigation.PushAsync(new vDetalles(
            tipo,
            identificacion,
            entryNombres.Text,
            entryApellidos.Text,
            dateFecha.Date,
            entryCorreo.Text,
            salario
        ));
    }
}