namespace RandomNumber
{
    partial class RandomNumber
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
            lblRandomNumber = new Label();
            txtRandomNumber = new TextBox();
            btnCalculate = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblRandomNumber
            // 
            lblRandomNumber.AutoSize = true;
            lblRandomNumber.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRandomNumber.Location = new Point(59, 63);
            lblRandomNumber.Name = "lblRandomNumber";
            lblRandomNumber.Size = new Size(219, 32);
            lblRandomNumber.TabIndex = 0;
            lblRandomNumber.Text = "Random Number:";
            lblRandomNumber.Click += lblRandomNumber_Click;
            // 
            // txtRandomNumber
            // 
            txtRandomNumber.Font = new Font("Segoe UI", 14F);
            txtRandomNumber.Location = new Point(295, 63);
            txtRandomNumber.Name = "txtRandomNumber";
            txtRandomNumber.Size = new Size(125, 39);
            txtRandomNumber.TabIndex = 1;
            txtRandomNumber.TextChanged += txtRandomNumber_TextChanged;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Segoe UI", 14F);
            btnCalculate.Location = new Point(94, 156);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(124, 40);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 14F);
            btnClear.Location = new Point(271, 156);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(124, 40);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // RandomNumber
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 299);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(txtRandomNumber);
            Controls.Add(lblRandomNumber);
            Name = "RandomNumber";
            Text = "Random Number";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRandomNumber;
        private TextBox txtRandomNumber;
        private Button btnCalculate;
        private Button btnClear;
    }
}
