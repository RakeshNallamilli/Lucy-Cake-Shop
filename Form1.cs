using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Globalization;

namespace Lucy_sCakeShop
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.CheckBox[] extraBoxes;
        private readonly decimal[] extraPrices = { 25, 50, 35, 25, 15, 80, 20, 75 };
        private readonly CultureInfo ukCulture = new CultureInfo("en-GB");

        string strTiers;
        string strIcing;
        string strIcingColour;
        string strPiping;

        decimal decIcingCost=0;
        decimal decTiersCost = 0;
        decimal decPipingCost=0;
        decimal decExtras = 0;
        decimal decOverallCost = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            extraBoxes = new System.Windows.Forms.CheckBox[] { ckbSugarFlower, ckbLettering, ckbSparkles, ckbCandles, ckbCandleHolders, ckbCentrepiece, ckbTierSeparators, ckbRibbon };
            
            lblDate.Text = "Date: " + DateTime.Now.ToString("dd/MM/yyyy");

            cboTiers.Items.Add("Single");
            cboTiers.Items.Add("Two tiers");
            cboTiers.Items.Add("Three tiers");

            cboIcing.Items.Add("White fondant");
            cboIcing.Items.Add("Royal icing");
            cboIcing.Items.Add("Coloured fondant");

            cboIcingColour.Items.Add("Ivory");
            cboIcingColour.Items.Add("Pink*");
            cboIcingColour.Items.Add("Blue");
            cboIcingColour.Items.Add("Green **");

            cboPiping.Items.Add("White");
            cboPiping.Items.Add("Pastel");
            cboPiping.Items.Add("Bright");
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            displayCost();
        }

        private void cboIcing_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboColourReset();
            strIcing = cboIcing.SelectedItem.ToString();

            switch (strIcing)
            {
                case "White fondant":
                    cboIcingColour.Items.Remove("Green**");
                    decIcingCost = 0;
                    break;
                case "Royal icing":
                    cboIcingColour.Items.Remove("Pink*");
                    decIcingCost = 600;
                    break;
                case "Coloured fondant":
                    cboIcingColour.Items.Remove("Green**");
                    decIcingCost = 720;
                    break;
            }
            displayCost();
        }
       
        
        private void cboTiers_SelectedIndexChanged(object sender, EventArgs e)
        {
            strTiers = cboTiers.SelectedItem.ToString();

            switch (strTiers)
            {
                case "Single":
                    decTiersCost = 0;
                    break;
                case "Two tiers":
                    decTiersCost = 280;
                    break;
                case "Three tiers":
                    decTiersCost = 490;
                    break;
            }
            displayCost();
        }
        private void cboColourReset()
        {
            cboIcingColour.Items.Clear();
            cboIcingColour.Items.Add("Ivory");
            cboIcingColour.Items.Add("Pink*");
            cboIcingColour.Items.Add("Blue");
            cboIcingColour.Items.Add("Green**");
        }

        private void cboPiping_SelectedIndexChanged(object sender, EventArgs e)
        {
            strPiping = cboPiping.SelectedItem.ToString();

            switch (strPiping)
            {
                case "White":
                    decPipingCost = 0;
                    break;
                case "Pastel":
                    decPipingCost = 320;
                    break;
                case "Bright":
                    decPipingCost = 540;
                    break;
            }

            displayCost();
        }
       
        private void cboIcingColour_SelectedIndexChanged(object sender, EventArgs e)
        {
            //strIcingColour = cboIcingColour.SelectedItem.ToString();
            
        }
         private void Extras_CheckedChanged(object sender, EventArgs e)
        { 
        displayCost();
      }

        private void displayCost()
        {
            decExtras = 0;
            for (int i = 0; i < extraBoxes.Length; i++)
            {
                if (extraBoxes[i].Checked)
                {
                    decExtras += extraPrices[i];
                }
            }
            decOverallCost = decExtras + decIcingCost + decPipingCost + decTiersCost;
            lblTotal.Text = decOverallCost.ToString("C2", ukCulture);
        }
    }
}
