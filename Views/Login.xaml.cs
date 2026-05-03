namespace mmorenoS3.Views;

public partial class Login : ContentPage
{
	string usuario = " ";
	string contrasena = " ";

	public Login()
	{
		InitializeComponent();
	}

	public Login(string usuarior, string contrasenar)
	{
		InitializeComponent();
		usuario = usuarior;
		contrasena = contrasenar;
	}

	private async void btnIniciar_Clicked(object sender, EventArgs e)
	{
		if (usuario == txtUsuario.Text && contrasena == txtContrasena.Text)
		{
			await Navigation.PushAsync(new Views.Home(usuario));
		}
		else
		{
			await DisplayAlertAsync("ERROR", "Usuario/Contraseña Incorrectos", "OK");
		}
	}

	private async void btnRegistro_Clicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Views.Registrar());
	}
}