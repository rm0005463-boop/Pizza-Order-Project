using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Pizza_Project
{

    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMeduim.Checked)
            {
                return Convert.ToSingle(rbMeduim.Tag);
            }
            else
                return Convert.ToSingle(rbLarg.Tag);
        }

        float GetSelectedCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToSingle(rbThinCrust.Tag);
            }
            else
                return Convert.ToSingle(rbThinkCrust.Tag);
        }
        float CalculeateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chbExtraChees.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbExtraChees.Tag);
            }
            if (chbOnion.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbOnion.Tag);
            }
            if (chbOlives.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbOlives.Tag);
            }
            if (chbTomatoes.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbTomatoes.Tag);
            }
            if (chbMushrooms.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbMushrooms.Tag);
            }
            if (chbGreenPeppers.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chbGreenPeppers.Tag);
            }

            return ToppingsTotalPrice;

        }
        float CalculaetTotalPrice()
        {
            return (GetSelectedSizePrice() + CalculeateToppingsPrice() + GetSelectedCrustPrice()) * (float)numericUpDown1.Value;
        }
        void UpdeteTotalPrice()
        {
            lbPrice.Text = "$" + CalculaetTotalPrice().ToString();
        }
        void UpdeteSize()
        {
            UpdeteTotalPrice();

            if (rbSmall.Checked)
            {
                lbSizeSummary.Text = "Small";
                return;
            }
            else if (rbMeduim.Checked)
            {
                lbSizeSummary.Text = "Meduim";
                return;
            }
            else
                lbSizeSummary.Text = "Large";
            return;
        }
        void UpdedeToppings()
        {
            UpdeteTotalPrice();
            string stToppings = "";

            if (chbExtraChees.Checked)
            {
                stToppings += "Extra Chees";
            }
            if (chbOnion.Checked)
            {
                stToppings += ", Onion";

            }
            if (chbOlives.Checked)
            {
                stToppings += ",Olives";

            }
            if (chbTomatoes.Checked)
            {
                stToppings += ", Tomatoes";

            }
            if (chbMushrooms.Checked)
            {
                stToppings += ",Mushrooms";

            }
            if (chbGreenPeppers.Checked)
            {
                stToppings += ", Green Peppers";

            }

            if (stToppings.StartsWith(","))
            {
                stToppings = stToppings.Substring(1, stToppings.Length - 1).Trim();
            }

            if (stToppings == "")
            {
                lbToppingsSummary.Text = "No Toppings";
            }

            lbToppingsSummary.Text = stToppings;
        }

        void UpdeteCrust()
        {
            UpdeteTotalPrice();
            if (rbThinCrust.Checked)
            {
                lbCrustSummary.Text = "Thin Crust";
                return;
            }
            else
                lbCrustSummary.Text = "Thick Crust";
        }
        void UpdeteSummaryOrder()
        {
            UpdeteSize();
            UpdedeToppings();
            UpdeteCrust();
            UpdeteTotalPrice();
        }

        void UpdeteWhereToEat()
        {
            if (rbEatIn.Checked)
            {
                lbWhereToEatsSummay.Text = "Eal In";
                return;
            }
            else
                lbWhereToEatsSummay.Text = "Take Out";
            return;
        }

        private void rbSmall_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdeteSize();
        }
        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteSize();
        }
        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteSize();
        }
        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteCrust();
        }
        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteCrust();
        }
        private void chbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void chbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void chbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void chbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void chbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void chbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdedeToppings();
        }
        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdeteWhereToEat();
        }

        private void bunOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Pliced Succssefly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrustType.Enabled = false;
                gbWhereToEat.Enabled = false;
                bunOrderPizza.Enabled = false;
            }
        }

        private void bunResetForm_Click(object sender, EventArgs e)
        {
            gbSize.Enabled = true;
            rbMeduim.Checked = true;
            gbToppings.Enabled = true;

            chbExtraChees.Checked = false;
            chbGreenPeppers.Checked = false;
            chbMushrooms.Checked = false;
            chbOlives.Checked = false;
            chbOnion.Checked = false;
            chbTomatoes.Checked = false;

            gbCrustType.Enabled = true;
            rbThinCrust.Checked = true;
            gbWhereToEat.Enabled = true;
            rbEatIn.Checked = true;
            bunOrderPizza.Enabled = true;

        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            UpdeteSummaryOrder();
        }

      
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdeteTotalPrice();
        }
    }
}
