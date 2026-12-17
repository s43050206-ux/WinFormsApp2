namespace WinFormsApp2
{
    partial class btnCaIc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            btnCalc = new Button();
            lblChange = new Label();
            lstDetail = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 60);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "商品金額:";

            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 89);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "客人付款:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(143, 57);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 2;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(143, 86);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(100, 23);
            txtPaid.TabIndex = 3;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(79, 115);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(75, 23);
            btnCalc.TabIndex = 4;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(172, 123);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(34, 15);
            lblChange.TabIndex = 5;
            lblChange.Text = "應找:";
            lblChange.Click += lblChange_Click;
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(287, 57);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(120, 94);
            lstDetail.TabIndex = 6;
            // 
            // btnCaIc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(508, 266);
            Controls.Add(lstDetail);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "btnCaIc";
            Text = "43050206王璽睿";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPrice;
        private TextBox txtPaid;
        private Button btnCalc;
        private Label lblChange;
        private ListBox lstDetail;
    }
}
