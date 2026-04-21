namespace mcardenasdeber1.Views;

public partial class Vhome : ContentPage
{
	public Vhome()
	{
		InitializeComponent();
	}

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        // Validaciones de campos vacíos
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlert("Error", "El campo 'Nombre' no debe estar vacío.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtApellido.Text))
        {
            await DisplayAlert("Error", "El campo 'Apellido' no debe estar vacío.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtEdad.Text))
        {
            await DisplayAlert("Error", "LLene los datos", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSalario.Text))
        {
            await DisplayAlert("Error", "Llene la informacion", "Aceptar");
            return;
        }

        // Validaciones de formato de valor ingresado
        if (!int.TryParse(txtEdad.Text, out int edad))
        {
            await DisplayAlert("Error", "Ingrese una edad", "Aceptar");
            return;
        }

        if (!double.TryParse(txtSalario.Text, out double salario))
        {
            await DisplayAlert("Error", "Ingrese un salario", "Aceptar");
            return;
        }

        // Valor y calulo del aporte IESS
        double porcentajeIESS = 9.45;
        double aporteIESS = salario * (porcentajeIESS / 100);

        string mensaje = $"Bienvenido {txtNombre.Text} {txtApellido.Text}\n" +
                         $"Tienes {edad} años\n" +
                         $"Tu aporte mensual es {aporteIESS:F2}";

        await DisplayAlert("Resultado", mensaje, "Aceptar");
    }

    private void txtSalario_TextChanged(object sender, TextChangedEventArgs e)
    {
        // Restricción para permitir solo números y un punto decimal
        var entry = (Entry)sender;
        string texto = entry.Text;

        if (!string.IsNullOrEmpty(texto) && !System.Text.RegularExpressions.Regex.IsMatch(texto, @"^[0-9]*[.,]?[0-9]*$"))
        {
            entry.Text = e.OldTextValue; // Revierte el cambio si no es válido
        }
    }

    private void txtEdad_TextChanged(object sender, TextChangedEventArgs e)
    {
        // Restricción para permitir solo numeros enteros
        var entry = (Entry)sender;

        if (!string.IsNullOrEmpty(entry.Text) && !System.Text.RegularExpressions.Regex.IsMatch(entry.Text, @"^[0-9]*$"))
        {
            entry.Text = e.OldTextValue; // Revertir el último cambio inválido
        }
    }

    private void btniniciar_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Principal());
    }
}