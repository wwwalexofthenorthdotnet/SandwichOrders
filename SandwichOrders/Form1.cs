using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SandwichOrders
{
    public partial class mainForm : Form
    {

        double price;
        public mainForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            
            price = CalculatePrice();

            lblPrice.Text ="Price: " + price.ToString("c");

        }

        private void chkSixInch_CheckedChanged(object sender, EventArgs e)
        {
            if (btnFootLong.Checked)
                btnFootLong.Checked = false;
        }

        private void chkFootlong_CheckedChanged(object sender, EventArgs e)
        {
            if (btnSixInch.Checked)
                btnSixInch.Checked = false;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int orderNum;
            price = CalculatePrice();
            Random generator = new Random();
            orderNum = generator.Next(1000);

            MessageBox.Show("Your Sub Costs: " + price.ToString("c"), "Order: " + orderNum);

        }

        private void chkLettuce_CheckedChanged(object sender, EventArgs e)
        {

        }
        public double CalculatePrice()
        {
            double price = 0.00;
            if (btnSixInch.Checked)
                price = price + 2.50;
            if (btnFootLong.Checked)
                price = price + 4;
            if (chkLettuce.Checked)
                price = price + 0.10;
            if (chkOnions.Checked)
                price = price + 0.10;
            if (chkTomato.Checked)
                price = price + 0.10;
            if (chkCheese.Checked)
                price = price + 0.50;

            return price;
        }

        private void chkCheese_CheckedChanged(object sender, EventArgs e)
        {
            //price = CalculatePrice();
            //lblPrice.Text = price.ToString("C");
        }
    }
}
