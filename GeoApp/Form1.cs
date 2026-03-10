namespace GeoApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        // El Dev B agrega su botón en la misma línea:
        this.Controls.Add(new Button { Text = "Abrir Círculo", Location = new Point(20, 60) });
    }
}