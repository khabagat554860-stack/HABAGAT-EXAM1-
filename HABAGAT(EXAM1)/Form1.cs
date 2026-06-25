namespace HABAGAT_EXAM1_
{
    public partial class Form1 : Form
    {
        List<Vehicle> fleet = new List<Vehicle>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            rtbLog.AppendText();

            foreach (Vehicle vehicle in fleet)
            {
                vehicle.IsEngineActive = true;

                string result = vehicle.ExecuteOperationalRoutine();

                rtbLog.AppendText(result + Environment.NewLine);
            }
        }
    }
}
