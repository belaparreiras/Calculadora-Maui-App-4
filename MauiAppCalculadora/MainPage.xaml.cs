using System.Data;
namespace MauiAppCalculadora
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        string currentNum = "";

        private void EqualClicked(object sender, EventArgs e)
        {
            // Usando DataTable para avaliar a expressão matemática
            var table = new DataTable();
            var value = table.Compute(currentNum, "");
            double result = Convert.ToDouble(value);
            lbl_resultado.Text = result + "";
     
        }

        private void NumberClicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            currentNum = currentNum + btn.Text;
            lbl_resultado.Text = currentNum;
        }

        private void OperatorClicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if(btn.Text == "+")
            {
                currentNum = currentNum + "+";
                lbl_resultado.Text = currentNum;
            }

        }
    }
}
