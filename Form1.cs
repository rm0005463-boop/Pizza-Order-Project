namespace Pizza_Project
{
    public partial class WelcomForm1 : Form
    {
        public WelcomForm1()
        {
            InitializeComponent();
        }

        private void btnShowOrderForm_Click(object sender, EventArgs e)
        {
            Form frm = new OrderForm();
            frm.Show();
        }
    }
}
