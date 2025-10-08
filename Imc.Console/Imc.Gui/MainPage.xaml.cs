namespace Imc.Gui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal imc = peso / (estatura * estatura);
            ImcLabel.Text = imc.ToString("G6");
            SituacionNutricionalLabel.Text = DeterminaEstadoNutricional(imc);

        }

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
        }
        private decimal IndiceDemasaCorporal (decimal peso, decimal estatura)
        {
            return peso / (estatura * estatura);
        }

        private string DeterminaEstadoNutricional(decimal imc)
        {
            if (imc < 18.5m)
            {
                return "peso bajo";
            }
            if (imc < 25.00m)
            {
                return "peso normal";
            }
            if (imc < 30.0m)
            {
                return "sobrepeso";
            }
            if ( imc < 40.0m)
            {
                return "obesidad";
            }
            return "obesidad extrema";
            
                
            
        }
    }
}
