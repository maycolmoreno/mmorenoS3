namespace mmorenoS3.Views;

public partial class Registrar : ContentPage
{
	public Registrar()
	{
		InitializeComponent();
	}

	private async void btnGuardar_Clicked(object sender, EventArgs e)
	{
		string usuarior = txtUsuarior.Text;
		string contrasenar = txtContrasenar.Text;
		await Navigation.PushAsync(new Login(usuarior, contrasenar));
		await DisplayAlertAsync("Alerta", "Usuario guardado", "Cerrar");
	}
}