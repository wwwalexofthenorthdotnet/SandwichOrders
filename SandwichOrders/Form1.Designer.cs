namespace SandwichOrders
{
    partial class mainForm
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
            this.bxSubSize = new System.Windows.Forms.GroupBox();
            this.lblChanges = new System.Windows.Forms.Label();
            this.lblChangesNumber = new System.Windows.Forms.Label();
            this.lblFixings = new System.Windows.Forms.Label();
            this.chkLettuce = new System.Windows.Forms.CheckBox();
            this.chkMustard = new System.Windows.Forms.CheckBox();
            this.chkOnions = new System.Windows.Forms.CheckBox();
            this.chkTomato = new System.Windows.Forms.CheckBox();
            this.chkMayonnaise = new System.Windows.Forms.CheckBox();
            this.chkCheese = new System.Windows.Forms.CheckBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnSixInch = new System.Windows.Forms.RadioButton();
            this.btnFootLong = new System.Windows.Forms.RadioButton();
            this.bxSubSize.SuspendLayout();
            this.SuspendLayout();
            // 
            // bxSubSize
            // 
            this.bxSubSize.Controls.Add(this.btnFootLong);
            this.bxSubSize.Controls.Add(this.btnSixInch);
            this.bxSubSize.Location = new System.Drawing.Point(29, 47);
            this.bxSubSize.Name = "bxSubSize";
            this.bxSubSize.Size = new System.Drawing.Size(200, 71);
            this.bxSubSize.TabIndex = 1;
            this.bxSubSize.TabStop = false;
            this.bxSubSize.Text = "SubSize";
            // 
            // lblChanges
            // 
            this.lblChanges.AutoSize = true;
            this.lblChanges.Location = new System.Drawing.Point(334, 47);
            this.lblChanges.Name = "lblChanges";
            this.lblChanges.Size = new System.Drawing.Size(82, 13);
            this.lblChanges.TabIndex = 2;
            this.lblChanges.Text = "Changes Made:";
            // 
            // lblChangesNumber
            // 
            this.lblChangesNumber.AutoSize = true;
            this.lblChangesNumber.Location = new System.Drawing.Point(337, 75);
            this.lblChangesNumber.Name = "lblChangesNumber";
            this.lblChangesNumber.Size = new System.Drawing.Size(13, 13);
            this.lblChangesNumber.TabIndex = 3;
            this.lblChangesNumber.Text = "0";
            // 
            // lblFixings
            // 
            this.lblFixings.AutoSize = true;
            this.lblFixings.Location = new System.Drawing.Point(29, 156);
            this.lblFixings.Name = "lblFixings";
            this.lblFixings.Size = new System.Drawing.Size(42, 13);
            this.lblFixings.TabIndex = 4;
            this.lblFixings.Text = "Fixings:";
            // 
            // chkLettuce
            // 
            this.chkLettuce.AutoSize = true;
            this.chkLettuce.Location = new System.Drawing.Point(29, 185);
            this.chkLettuce.Name = "chkLettuce";
            this.chkLettuce.Size = new System.Drawing.Size(62, 17);
            this.chkLettuce.TabIndex = 5;
            this.chkLettuce.Text = "Lettuce";
            this.chkLettuce.UseVisualStyleBackColor = true;
            this.chkLettuce.CheckedChanged += new System.EventHandler(this.chkLettuce_CheckedChanged);
            // 
            // chkMustard
            // 
            this.chkMustard.AutoSize = true;
            this.chkMustard.Location = new System.Drawing.Point(123, 220);
            this.chkMustard.Name = "chkMustard";
            this.chkMustard.Size = new System.Drawing.Size(64, 17);
            this.chkMustard.TabIndex = 6;
            this.chkMustard.Text = "Mustard";
            this.chkMustard.UseVisualStyleBackColor = true;
            // 
            // chkOnions
            // 
            this.chkOnions.AutoSize = true;
            this.chkOnions.Location = new System.Drawing.Point(29, 220);
            this.chkOnions.Name = "chkOnions";
            this.chkOnions.Size = new System.Drawing.Size(54, 17);
            this.chkOnions.TabIndex = 8;
            this.chkOnions.Text = "Onion";
            this.chkOnions.UseVisualStyleBackColor = true;
            // 
            // chkTomato
            // 
            this.chkTomato.AutoSize = true;
            this.chkTomato.Location = new System.Drawing.Point(123, 185);
            this.chkTomato.Name = "chkTomato";
            this.chkTomato.Size = new System.Drawing.Size(62, 17);
            this.chkTomato.TabIndex = 7;
            this.chkTomato.Text = "Tomato";
            this.chkTomato.UseVisualStyleBackColor = true;
            // 
            // chkMayonnaise
            // 
            this.chkMayonnaise.AutoSize = true;
            this.chkMayonnaise.Location = new System.Drawing.Point(209, 220);
            this.chkMayonnaise.Name = "chkMayonnaise";
            this.chkMayonnaise.Size = new System.Drawing.Size(83, 17);
            this.chkMayonnaise.TabIndex = 10;
            this.chkMayonnaise.Text = "Mayonnaise";
            this.chkMayonnaise.UseVisualStyleBackColor = true;
            // 
            // chkCheese
            // 
            this.chkCheese.AutoSize = true;
            this.chkCheese.Location = new System.Drawing.Point(209, 185);
            this.chkCheese.Name = "chkCheese";
            this.chkCheese.Size = new System.Drawing.Size(62, 17);
            this.chkCheese.TabIndex = 9;
            this.chkCheese.Text = "Cheese";
            this.chkCheese.UseVisualStyleBackColor = true;
            this.chkCheese.CheckedChanged += new System.EventHandler(this.chkCheese_CheckedChanged);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(153, 264);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(103, 23);
            this.btnCalculate.TabIndex = 11;
            this.btnCalculate.Text = "Calculate Price";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(304, 264);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(103, 23);
            this.btnSubmit.TabIndex = 12;
            this.btnSubmit.Text = "Submit Final Order";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Location = new System.Drawing.Point(458, 307);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(75, 23);
            this.btnQuit.TabIndex = 13;
            this.btnQuit.Text = "Exit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(37, 307);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(34, 13);
            this.lblPrice.TabIndex = 14;
            this.lblPrice.Text = "Price:";
            // 
            // btnSixInch
            // 
            this.btnSixInch.AutoSize = true;
            this.btnSixInch.Checked = true;
            this.btnSixInch.Location = new System.Drawing.Point(11, 28);
            this.btnSixInch.Name = "btnSixInch";
            this.btnSixInch.Size = new System.Drawing.Size(63, 17);
            this.btnSixInch.TabIndex = 2;
            this.btnSixInch.TabStop = true;
            this.btnSixInch.Text = "Six Inch";
            this.btnSixInch.UseVisualStyleBackColor = true;
            // 
            // btnFootLong
            // 
            this.btnFootLong.AutoSize = true;
            this.btnFootLong.Location = new System.Drawing.Point(103, 28);
            this.btnFootLong.Name = "btnFootLong";
            this.btnFootLong.Size = new System.Drawing.Size(66, 17);
            this.btnFootLong.TabIndex = 3;
            this.btnFootLong.Text = "Footlong";
            this.btnFootLong.UseVisualStyleBackColor = true;
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(554, 342);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.chkMayonnaise);
            this.Controls.Add(this.chkCheese);
            this.Controls.Add(this.chkOnions);
            this.Controls.Add(this.chkTomato);
            this.Controls.Add(this.chkMustard);
            this.Controls.Add(this.chkLettuce);
            this.Controls.Add(this.lblFixings);
            this.Controls.Add(this.lblChangesNumber);
            this.Controls.Add(this.lblChanges);
            this.Controls.Add(this.bxSubSize);
            this.Name = "mainForm";
            this.Text = "Subway Order";
            this.bxSubSize.ResumeLayout(false);
            this.bxSubSize.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox bxSubSize;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label lblChanges;
        private System.Windows.Forms.Label lblChangesNumber;
        private System.Windows.Forms.Label lblFixings;
        private System.Windows.Forms.CheckBox chkLettuce;
        private System.Windows.Forms.CheckBox chkMustard;
        private System.Windows.Forms.CheckBox chkOnions;
        private System.Windows.Forms.CheckBox chkTomato;
        private System.Windows.Forms.CheckBox chkMayonnaise;
        private System.Windows.Forms.CheckBox chkCheese;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.RadioButton btnFootLong;
        private System.Windows.Forms.RadioButton btnSixInch;
    }
}

