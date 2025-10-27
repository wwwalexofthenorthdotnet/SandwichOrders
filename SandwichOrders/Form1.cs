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
        public mainForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double price = 0.00;
            if (chkSixInch.Checked)
                price = price + 2.50;
            if (chkFootlong.Checked)
                price = price + 4;
            if (chkLettuce.Checked)
                price = price + 0.10;
            if (chkOnions.Checked)
                price = price + 0.10; 
            if (chkTomato.Checked)
                price = price + 0.10;
            if (chkCheese.Checked)
                price = price + 0.50;

            lblPrice.Text ="Price: " + price.ToString("c");

        }

        private void chkSixInch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFootlong.Checked)
                chkFootlong.Checked = false;
        }

        private void chkFootlong_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSixInch.Checked)
                chkSixInch.Checked = false;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int orderNum;
            Random generator = new Random();
            orderNum = generator.Next(100);
        }
    }
}
