using System.Diagnostics.Eventing.Reader;

namespace yeng
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            sint age = int.Parse(txtAge.Text);

            if (rbFemale.Checked)
            {
                if (age >= 18)
                {
                    lblResult.Text = "Qualified: Female Debutant";
                }
                else
                {
                    lblResult.Text = "Not Qualified :Female must be at least 18";
                }

            }
            else if (rbMale.Checked)
            {
                if (age >= 21)
                {
                    lblResult.Text = "Qualified: Male Debutant";
                }
                else
                {
                    lblResult.Text = "Not Qualified :Female must be at least 18";
                }
            }
            else
            {
                lblResult.Text = "Please select Gender";
            }
        }
    }
}
