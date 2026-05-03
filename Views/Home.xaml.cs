namespace mmorenoS3.Views;

public partial class Home : ContentPage
{
	public Home(string usuario)
	{
		InitializeComponent();
		DisplayAlertAsync("BIENVENIDO", usuario, "OK");
		lblUsuario.Text = "Usuario conectado: " + usuario;
	}

	private void btnSaludo_Clicked(object sender, EventArgs e)
	{
	}
}