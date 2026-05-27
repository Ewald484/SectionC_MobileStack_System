using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SectionC_MobileStack_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string code = txtCode.Text;
            string make = txtMake.Text;
            int quantity = Convert.ToInt32(txtQuantity.Text);

            string output = $"Code: {code}, Make: {make}, Quantity: {quantity}";

            lstOutput.Items.Add(output);

            lblOutput.Text = "Record Added";

            if (code == "" && make == "" && quantity == 0)
            {
                lblOutput.Text = "Invalid Record";
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            string code = txtCode.Text.Trim();

            for (int i = 0; i < lstOutput.Items.Count; i++)
            {

                if (lstOutput.Items[i].ToString().Contains(code))
                {
                    lstOutput.Items.RemoveAt(i);
                    lblOutput.Text = "Record Deleted";
                    return;
                }

                else
                {
                    lblOutput.Text = "Record Not Found";
                }
            }
        }
    
        private void btnFind_Click(object sender, EventArgs e)
        {

            string code = txtCode.Text.Trim();
            

            for (int i = 0; i < lstOutput.Items.Count; i++)
            {
                if (lstOutput.Items[i].ToString().Contains(code))
                {
                    lblOutput.Text = "Record Found";
                    return;
                }
                else
                {
                    lblOutput.Text = "Record Not Found";
                }
            }

        }
    }
}
