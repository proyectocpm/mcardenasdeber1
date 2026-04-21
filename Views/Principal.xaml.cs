namespace mcardenasdeber1.Views;

public partial class Principal : ContentPage
{
	public Principal()
	{
		InitializeComponent();
	}

	private void btnselecionar_Clicked(object sender, EventArgs e)
	{
        if (pPaises.SelectedIndex == -1)
        {
            DisplayAlert("Aviso", "Por favor seleccione un país", "Cerrar");
        }
        else
        {
            string dato = pPaises.Items[pPaises.SelectedIndex].ToString();
            DisplayAlert("País seleccionado", dato, "Cerrar");
        }
    }

    private void btnFecha_Clicked(object sender, EventArgs e)
    {
        string fecha = dpFecha.Date.ToString();
        DisplayAlertAsync("fecha", fecha, "cerrar");
    }
}