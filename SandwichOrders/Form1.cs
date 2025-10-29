using System;
using System.Collections;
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
        bool sixInch = true, footlong = false;
        int changes = 0;
        List<string> fixings = new List<string>();

        public mainForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            
            price = CalculatePrice();

            lblPrice.Text ="Price: " + price.ToString("c");

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            string message = "Are you sure you would like to quit? \n Unsaved data will be lost.";
            string title = "Quit";
          
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {
                Close();
            }

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int orderNum;
            string subLength = "Six Inch";
            price = CalculatePrice();
            Random generator = new Random();
            orderNum = generator.Next(1000);

            if (sixInch)
                subLength = "Six Inch";
            else if (footlong)
                subLength = "Footlong";

            string message = "Your Sub Costs: " + price.ToString("c") + "\n" + subLength + "\n" + string.Join(Environment.NewLine, fixings); ;
            string title = "Order: " + orderNum;
            MessageBox.Show(message, title);

            btnSixInch.Checked = true;
            btnFootLong.Checked = false;
            chkLettuce.Checked = false;
            chkTomato.Checked = false;
            chkOnions.Checked = false;
            chkCheese.Checked = false;
            chkMayonnaise.Checked = false;
            chkMustard.Checked = false;
            fixings.Clear();
        }

        private void chkLettuce_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkLettuce.Checked)
            {
                changes = changes + 1;
                fixings.Add("lettuce");
            }
            else if (!chkLettuce.Checked)
            {
                changes = changes - 1;
                fixings.Remove("lettuce");
            }
            lblChangesNumber.Text = changes.ToString();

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
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkCheese.Checked)
            {
                changes = changes + 1;
                fixings.Add("cheese");
            }
            else if (!chkCheese.Checked)
            {
                changes = changes - 1;
                fixings.Remove("cheese");
            }
            lblChangesNumber.Text = changes.ToString();

        }

        private void chkTomato_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkTomato.Checked)
            {
                changes = changes + 1;
                fixings.Remove("tomato");
            }
            else if (!chkTomato.Checked)
            {
                changes = changes - 1;
                fixings.Remove("tomato");
            }
            lblChangesNumber.Text = changes.ToString();

        }

        private void chkOnions_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkOnions.Checked)
            {
                changes = changes + 1;
                fixings.Add("onions");
            }
            else if (!chkOnions.Checked)
            {
                changes = changes - 1;
                fixings.Remove("onions");
            }
            lblChangesNumber.Text = changes.ToString();

        }

        private void chkMustard_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkMustard.Checked)
            {
                changes = changes + 1;
                fixings.Add("mustard");
            }
            else if (!chkMustard.Checked)
            {
                changes = changes - 1;
                fixings.Remove("mustard");
            }
            lblChangesNumber.Text = changes.ToString();

        }

        private void chkMayonnaise_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (chkMayonnaise.Checked)
            {
                changes = changes + 1;
                fixings.Add("mayonnaise");
            }
            else if (!chkMayonnaise.Checked)
            {
                changes = changes - 1;
                fixings.Remove("mayonnaise");
            }
            lblChangesNumber.Text = changes.ToString();

        }

        private void btnFootLong_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (btnFootLong.Checked)
            {
                footlong = true;
                sixInch = false;
            }

        }

        private void btnSixInch_CheckedChanged(object sender, EventArgs e)
        {
            price = CalculatePrice();
            lblPrice.Text = price.ToString("C");
            if (btnSixInch.Checked)
            {
                sixInch = true;
                footlong = false;
            }
        }
    }
}
