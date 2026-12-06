namespace Lucy_sCakeShop
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cboTiers = new System.Windows.Forms.ComboBox();
            this.cboIcing = new System.Windows.Forms.ComboBox();
            this.cboIcingColour = new System.Windows.Forms.ComboBox();
            this.cboPiping = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ckbSugarFlower = new System.Windows.Forms.CheckBox();
            this.ckbLettering = new System.Windows.Forms.CheckBox();
            this.ckbSparkles = new System.Windows.Forms.CheckBox();
            this.ckbCandles = new System.Windows.Forms.CheckBox();
            this.ckbCandleHolders = new System.Windows.Forms.CheckBox();
            this.ckbCentrepiece = new System.Windows.Forms.CheckBox();
            this.ckbTierSeparators = new System.Windows.Forms.CheckBox();
            this.ckbRibbon = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cboTiers
            // 
            this.cboTiers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTiers.FormattingEnabled = true;
            this.cboTiers.Location = new System.Drawing.Point(37, 54);
            this.cboTiers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboTiers.Name = "cboTiers";
            this.cboTiers.Size = new System.Drawing.Size(160, 24);
            this.cboTiers.TabIndex = 0;
            this.cboTiers.SelectedIndexChanged += new System.EventHandler(this.cboTiers_SelectedIndexChanged);
            // 
            // cboIcing
            // 
            this.cboIcing.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIcing.FormattingEnabled = true;
            this.cboIcing.Location = new System.Drawing.Point(37, 113);
            this.cboIcing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboIcing.Name = "cboIcing";
            this.cboIcing.Size = new System.Drawing.Size(160, 24);
            this.cboIcing.TabIndex = 1;
            this.cboIcing.SelectedIndexChanged += new System.EventHandler(this.cboIcing_SelectedIndexChanged);
            // 
            // cboIcingColour
            // 
            this.cboIcingColour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIcingColour.FormattingEnabled = true;
            this.cboIcingColour.Location = new System.Drawing.Point(37, 172);
            this.cboIcingColour.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboIcingColour.Name = "cboIcingColour";
            this.cboIcingColour.Size = new System.Drawing.Size(160, 24);
            this.cboIcingColour.TabIndex = 2;
            this.cboIcingColour.SelectedIndexChanged += new System.EventHandler(this.cboIcingColour_SelectedIndexChanged);
            // 
            // cboPiping
            // 
            this.cboPiping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPiping.FormattingEnabled = true;
            this.cboPiping.Location = new System.Drawing.Point(37, 230);
            this.cboPiping.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboPiping.Name = "cboPiping";
            this.cboPiping.Size = new System.Drawing.Size(160, 24);
            this.cboPiping.TabIndex = 3;
            this.cboPiping.SelectedIndexChanged += new System.EventHandler(this.cboPiping_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Number of Tiers:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Icing:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 153);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Icing Colour:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 210);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Piping:";
            // 
            // ckbSugarFlower
            // 
            this.ckbSugarFlower.AutoSize = true;
            this.ckbSugarFlower.Location = new System.Drawing.Point(60, 26);
            this.ckbSugarFlower.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbSugarFlower.Name = "ckbSugarFlower";
            this.ckbSugarFlower.Size = new System.Drawing.Size(108, 20);
            this.ckbSugarFlower.TabIndex = 8;
            this.ckbSugarFlower.Text = "Sugar Flower";
            this.ckbSugarFlower.UseVisualStyleBackColor = true;
            this.ckbSugarFlower.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbLettering
            // 
            this.ckbLettering.AutoSize = true;
            this.ckbLettering.Location = new System.Drawing.Point(60, 60);
            this.ckbLettering.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbLettering.Name = "ckbLettering";
            this.ckbLettering.Size = new System.Drawing.Size(80, 20);
            this.ckbLettering.TabIndex = 9;
            this.ckbLettering.Text = "Lettering";
            this.ckbLettering.UseVisualStyleBackColor = true;
            this.ckbLettering.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbSparkles
            // 
            this.ckbSparkles.AutoSize = true;
            this.ckbSparkles.Location = new System.Drawing.Point(60, 90);
            this.ckbSparkles.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbSparkles.Name = "ckbSparkles";
            this.ckbSparkles.Size = new System.Drawing.Size(83, 20);
            this.ckbSparkles.TabIndex = 10;
            this.ckbSparkles.Text = "Sparkles";
            this.ckbSparkles.UseVisualStyleBackColor = true;
            this.ckbSparkles.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbCandles
            // 
            this.ckbCandles.AutoSize = true;
            this.ckbCandles.Location = new System.Drawing.Point(60, 121);
            this.ckbCandles.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbCandles.Name = "ckbCandles";
            this.ckbCandles.Size = new System.Drawing.Size(79, 20);
            this.ckbCandles.TabIndex = 11;
            this.ckbCandles.Text = "Candles";
            this.ckbCandles.UseVisualStyleBackColor = true;
            this.ckbCandles.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbCandleHolders
            // 
            this.ckbCandleHolders.AutoSize = true;
            this.ckbCandleHolders.Location = new System.Drawing.Point(60, 150);
            this.ckbCandleHolders.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbCandleHolders.Name = "ckbCandleHolders";
            this.ckbCandleHolders.Size = new System.Drawing.Size(123, 20);
            this.ckbCandleHolders.TabIndex = 12;
            this.ckbCandleHolders.Text = "Candle Holders";
            this.ckbCandleHolders.UseVisualStyleBackColor = true;
            this.ckbCandleHolders.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbCentrepiece
            // 
            this.ckbCentrepiece.AutoSize = true;
            this.ckbCentrepiece.Location = new System.Drawing.Point(60, 180);
            this.ckbCentrepiece.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbCentrepiece.Name = "ckbCentrepiece";
            this.ckbCentrepiece.Size = new System.Drawing.Size(102, 20);
            this.ckbCentrepiece.TabIndex = 13;
            this.ckbCentrepiece.Text = "Centerpiece";
            this.ckbCentrepiece.UseVisualStyleBackColor = true;
            this.ckbCentrepiece.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbTierSeparators
            // 
            this.ckbTierSeparators.AutoSize = true;
            this.ckbTierSeparators.Location = new System.Drawing.Point(60, 209);
            this.ckbTierSeparators.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTierSeparators.Name = "ckbTierSeparators";
            this.ckbTierSeparators.Size = new System.Drawing.Size(123, 20);
            this.ckbTierSeparators.TabIndex = 14;
            this.ckbTierSeparators.Text = "Tier Separators";
            this.ckbTierSeparators.UseVisualStyleBackColor = true;
            this.ckbTierSeparators.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // ckbRibbon
            // 
            this.ckbRibbon.AutoSize = true;
            this.ckbRibbon.Location = new System.Drawing.Point(60, 239);
            this.ckbRibbon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbRibbon.Name = "ckbRibbon";
            this.ckbRibbon.Size = new System.Drawing.Size(73, 20);
            this.ckbRibbon.TabIndex = 15;
            this.ckbRibbon.Text = "Ribbon";
            this.ckbRibbon.UseVisualStyleBackColor = true;
            this.ckbRibbon.CheckedChanged += new System.EventHandler(this.Extras_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ckbRibbon);
            this.groupBox1.Controls.Add(this.ckbTierSeparators);
            this.groupBox1.Controls.Add(this.ckbCentrepiece);
            this.groupBox1.Controls.Add(this.ckbCandleHolders);
            this.groupBox1.Controls.Add(this.ckbCandles);
            this.groupBox1.Controls.Add(this.ckbSparkles);
            this.groupBox1.Controls.Add(this.ckbLettering);
            this.groupBox1.Controls.Add(this.ckbSugarFlower);
            this.groupBox1.Location = new System.Drawing.Point(251, 34);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(251, 274);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Extras";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(37, 330);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 28);
            this.btnCalculate.TabIndex = 16;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(241, 330);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(119, 52);
            this.lblTotal.TabIndex = 17;
            this.lblTotal.Text = "Total";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(253, 446);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(246, 32);
            this.label5.TabIndex = 18;
            this.label5.Text = "*Pink not available in Royal icing.\r\n**Green not available in fondant icing.     " +
    " ";
            // 
            // lblDate
            // 
            this.lblDate.AccessibleName = "lblDate";
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(24, 410);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(0, 16);
            this.lblDate.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 489);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboPiping);
            this.Controls.Add(this.cboIcingColour);
            this.Controls.Add(this.cboIcing);
            this.Controls.Add(this.cboTiers);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Lucy\'s Cake Shop";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboTiers;
        private System.Windows.Forms.ComboBox cboIcing;
        private System.Windows.Forms.ComboBox cboIcingColour;
        private System.Windows.Forms.ComboBox cboPiping;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox ckbSugarFlower;
        private System.Windows.Forms.CheckBox ckbLettering;
        private System.Windows.Forms.CheckBox ckbSparkles;
        private System.Windows.Forms.CheckBox ckbCandles;
        private System.Windows.Forms.CheckBox ckbCandleHolders;
        private System.Windows.Forms.CheckBox ckbCentrepiece;
        private System.Windows.Forms.CheckBox ckbTierSeparators;
        private System.Windows.Forms.CheckBox ckbRibbon;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDate;
    }
}

