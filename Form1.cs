using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Make_Your_Pizza
{
    public partial class Form1 : Form
    {

        Single TotalPrice = 30;
        public Form1()
        {
            InitializeComponent();
        }

        void Modify( bool State , Single price  )
        {
            if (State)
            {
                TotalPrice += price;
                lbTotalPriceChoice.Text = "$" + TotalPrice.ToString();
            }
            else
            {
                TotalPrice -= price;
                lbTotalPriceChoice.Text = "$" + TotalPrice.ToString();
            }
        }
        void Modify(bool State, Single price , string Topping)
        {
            if (lbToppingsChoice.Text == "No Toppings")
            {
                lbToppingsChoice.Text = "";
            }

            if (State)
            {
                TotalPrice += price;
                lbTotalPriceChoice.Text = "$" + TotalPrice.ToString();
                lbToppingsChoice.Text += Topping + " , ";
            }
            else
            {
                TotalPrice -= price;
                lbTotalPriceChoice.Text = "$" + TotalPrice.ToString();
                lbToppingsChoice.Text = lbToppingsChoice.Text.Remove(lbToppingsChoice.Text.IndexOf(Topping), Topping.Length + 3);

            }
            if ( lbToppingsChoice.Text == "")
            {
                lbToppingsChoice.Text = "No Toppings";
            }
        }

        //void Update_Order_Summary()
        //{
            
        //    rdSmall_CheckedChanged(rdSmall, EventArgs.Empty);
        //    rdMeduim_CheckedChanged(rdMeduim, EventArgs.Empty);
        //    rdLarge_CheckedChanged(rdLarge, EventArgs.Empty);
        //    rdThinCrust_CheckedChanged(rdThinCrust, EventArgs.Empty);
        //    rdThinkCrust_CheckedChanged(rdThinkCrust, EventArgs.Empty);
        //    rbEatIn_CheckedChanged(rbEatIn, EventArgs.Empty);
        //    rdTakeOut_CheckedChanged(rdTakeOut, EventArgs.Empty);
        //    cbExtraChees_CheckedChanged(cbExtraChees, EventArgs.Empty);
        //    cbTomatoes_CheckedChanged(cbTomatoes, EventArgs.Empty);
        //    cbOnion_CheckedChanged(cbOnion, EventArgs.Empty);
        //    cbGreenPeppers_CheckedChanged(cbGreenPeppers, EventArgs.Empty);
        //    cbMushrooms_CheckedChanged(cbMushrooms, EventArgs.Empty);
        //    cbOlives_CheckedChanged(cbOlives, EventArgs.Empty);
        //}

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeChoice.Text = "Small";
            Modify(rdSmall.Checked,Convert.ToSingle(rdSmall.Tag));
        }
        private void rdMeduim_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeChoice.Text = "Meduim";
            Modify(rdMeduim.Checked, Convert.ToSingle(rdMeduim.Tag));
        }
        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            lbSizeChoice.Text = "Large";
            Modify(rdLarge.Checked , Convert.ToSingle(rdLarge.Tag));
        }



        private void rdThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            lbCrustTypeChoice.Text = "Thin Crust";
            Modify(rdThinCrust.Checked, Convert.ToSingle(rdThinCrust.Tag));
        }
        private void rdThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            lbCrustTypeChoice.Text = "Think Crust";
            Modify(rdThinkCrust.Checked, Convert.ToSingle(rdThinkCrust.Tag));
        }




        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatChoice.Text = "Eat In";
        }
        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            lbWhereToEatChoice.Text = "Take Out";
        }




        private void cbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbExtraChees.Checked, Convert.ToSingle(cbExtraChees.Tag), cbExtraChees.Text);
        }
        private void cbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbTomatoes.Checked, Convert.ToSingle(cbTomatoes.Tag), cbTomatoes.Text);
        }
        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbOnion.Checked, Convert.ToSingle(cbOnion.Tag), cbOnion.Text);
        }
        private void cbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbGreenPeppers.Checked, Convert.ToSingle(cbGreenPeppers.Tag) , cbGreenPeppers.Text);
        }
        private void cbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbMushrooms.Checked, Convert.ToSingle(cbMushrooms.Tag) , cbMushrooms.Text);
        }
        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            Modify(cbOlives.Checked, Convert.ToSingle(cbOlives.Tag) , cbOlives.Text);
        }
    
        void Reset_Toppings()
        {
            cbExtraChees.Checked = false;
            cbMushrooms.Checked = false;
            cbOlives.Checked = false;
            cbGreenPeppers.Checked = false;
            cbOnion.Checked = false;
            cbTomatoes.Checked = false;
        }
        void Reset_Size()
        {
            rdSmall.Checked = false;
            rdMeduim.Checked = true;
            rdLarge.Checked = false;
        }
        void Reset_Order_Summary()
        {
            lbSizeChoice.Text = "";
            lbCrustTypeChoice.Text = "";
            lbTotalPriceChoice.Text = "$30";
            lbToppingsChoice.Text = "";
            lbWhereToEatChoice.Text = "";
        }
        void En_Dis_abled_Grp_Button(bool Check)
        {
            gbSize.Enabled = Check;
            gbCrustType.Enabled = Check;
            gbWhereToEat.Enabled = Check;
            gbToppings.Enabled = Check;
            btnOrderPizza.Enabled = Check;
        }
        void Reset_Where_To_Eat()
        {
            rdTakeOut.Checked = false;
            rbEatIn.Checked = true;
        }
        void Reset_Crust_Type()
        {
            rdThinCrust.Checked = true;
            rdThinkCrust.Checked = false;

        }
        void ResetForm()
        {
            En_Dis_abled_Grp_Button(true);
            Reset_Toppings();
            Reset_Size();
            Reset_Order_Summary();
            Reset_Where_To_Eat();
            Reset_Crust_Type();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
           DialogResult Result =  MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

          if ( Result == DialogResult.OK)
            {
                MessageBox.Show("Oreder Placed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                En_Dis_abled_Grp_Button(false);
            }
            
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Update_Order_Summary();
        }


    }
}
