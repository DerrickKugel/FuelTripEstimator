namespace FuelCostTracker
{
    public partial class FuelCostTracker : Form
    {
        public FuelCostTracker()
        {
            InitializeComponent();
        }

        private void calcualteButton_Click(object sender, EventArgs e)
        {
            // Try to read the miles input
            if (!double.TryParse(milesTextBox.Text, out double miles) || miles <= 0)
            {
                MessageBox.Show("Please enter a valid number of miles.");
                return;
            }

            // Try to read the MPG input
            if (!double.TryParse(mpgTextBox.Text, out double mpg) || mpg <= 0)
            {
                MessageBox.Show("Please enter a valid MPG value.");
                return;
            }

            // Try to read the gas price input
            if (!double.TryParse(gasPriceTextBox.Text, out double gasPrice) || gasPrice <= 0)
            {
                MessageBox.Show("Please enter a valid gas price.");
                return;
            }

            //Tank Capacity (fixed for Karin's 2016 Elantra)
            double tankCapacity = 11.0;

            // Calculate gallons needed
            double gallonsNeeded = miles / mpg;

            // Calculate total cost
            double totalCost = gallonsNeeded * gasPrice;

            //Calculate ranger per full tank
            double milesPerTank = mpg * tankCapacity;

            //Calculate number of gas stops
            int gasStops = (int)Math.Ceiling(miles / milesPerTank);

            // Display result formatted as currency
            resultTextBox.Text = totalCost.ToString("C2");

            //Display gas stops in it's own textbox
            gasStopsTextbox.Text = gasStops.ToString();
        }
    }
}
