using System;
using System.Data;  
using System.Windows.Forms;

namespace Martin_Calculator
{
    public partial class Form1 : Form
    {
        string expression = ""; 

        public Form1()
        {
            InitializeComponent();
        }
        private void Numbers_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            expression += b.Text;
            txtOutput.Text = expression;
        }

        private void Operators_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (expression.Length > 0)
            {
                expression += " " + b.Text + " ";
                txtOutput.Text = expression;
            }
        }
        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                string exp = expression.Replace("×", "*").Replace("÷", "/");

                DataTable dt = new DataTable();
                var result = dt.Compute(exp, "");

                txtOutput.Text = result.ToString();

                expression = result.ToString();
            }
            catch (DivideByZeroException)
            {
                txtOutput.Text = "Cannot divide by zero";
                expression = "";
            }
            catch (Exception)
            {
                txtOutput.Text = "Invalid Expression";
                expression = "";
            }
        }
        private void btnCE_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(expression))
                {
                    expression = expression.Trim();
                    int lastSpace = expression.LastIndexOf(' ');
                    if (lastSpace >= 0)
                        expression = expression.Substring(0, lastSpace);
                    else
                        expression = "";
                }

                txtOutput.Text = string.IsNullOrEmpty(expression) ? "0" : expression;
            }
            catch
            {
                txtOutput.Text = "Error";
            }
        }
        private void btnC_Click(object sender, EventArgs e)
        {
            expression = "";
            txtOutput.Text = "0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
