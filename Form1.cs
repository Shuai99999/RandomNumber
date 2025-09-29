namespace RandomNumber
{
    public partial class RandomNumber : Form
    {
        public RandomNumber()
        {
            InitializeComponent();
        }

        private void lblRandomNumber_Click(object sender, EventArgs e)
        {

        }

        private void txtRandomNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRandomNumber.Text = "";
            txtRandomNumber.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int theNumber;
            Random number = new Random();
            theNumber = number.Next(101);
            txtRandomNumber.Text = theNumber.ToString();
        }
    }
}
