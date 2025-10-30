namespace ARodriguezTallerS3.Views;

public partial class vDetalles : ContentPage
{

    private readonly string tipo;
    private readonly string identificacion;
    private readonly string nombres;
    private readonly string apellidos;
    private readonly DateTime fecha;
    private readonly string correo;
    private readonly decimal salario;
    public vDetalles(string tipo, string identificacion, string nombres, string apellidos,
                       DateTime fecha, string correo, decimal salario)
	{
		InitializeComponent();

        this.tipo = tipo;
        this.identificacion = identificacion;
        this.nombres = nombres;
        this.apellidos = apellidos;
        this.fecha = fecha;
        this.correo = correo;
        this.salario = salario;

        // Cálculo directo del aporte IESS
        decimal aporteIESS = salario * 0.0945m;

        // Mostrar en labels
        lblTipo.Text = tipo;
        lblIdentificacion.Text = identificacion;
        lblNombres.Text = nombres;
        lblApellidos.Text = apellidos;
        lblFecha.Text = fecha.ToShortDateString();
        lblCorreo.Text = correo;
        lblSalario.Text = salario.ToString("C2");
        lblAporte.Text = aporteIESS.ToString("C2");
    }

    private async void OnExportarClicked(object sender, EventArgs e)
    {
        decimal aporteIESS = salario * 0.0945m;

        string fileName = Path.Combine(FileSystem.AppDataDirectory, "contacto.txt");
        string contenido =
            $"Tipo: {tipo}\n" +
            $"Identificación: {identificacion}\n" +
            $"Nombres: {nombres}\n" +
            $"Apellidos: {apellidos}\n" +
            $"Fecha: {fecha:d}\n" +
            $"Correo: {correo}\n" +
            $"Salario: {salario:C2}\n" +
            $"Aporte IESS: {aporteIESS:C2}\n";

        File.WriteAllText(fileName, contenido);
        await DisplayAlert("Éxito", $"Archivo exportado en:\n{fileName}", "OK");
    }
}