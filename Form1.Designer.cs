namespace Pizza_Project
{
    partial class WelcomForm1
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
            btnShowOrderForm = new Button();
            SuspendLayout();
            // 
            // btnShowOrderForm
            // 
            btnShowOrderForm.BackColor = Color.OldLace;
            btnShowOrderForm.FlatAppearance.MouseDownBackColor = Color.Silver;
            btnShowOrderForm.FlatStyle = FlatStyle.Flat;
            btnShowOrderForm.Font = new Font("Bookman Old Style", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnShowOrderForm.ForeColor = Color.DimGray;
            btnShowOrderForm.Location = new Point(555, 506);
            btnShowOrderForm.Name = "btnShowOrderForm";
            btnShowOrderForm.Size = new Size(267, 88);
            btnShowOrderForm.TabIndex = 0;
            btnShowOrderForm.Text = "Order Now";
            btnShowOrderForm.UseVisualStyleBackColor = false;
            btnShowOrderForm.Click += btnShowOrderForm_Click;
            // 
            // WelcomForm1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            BackgroundImage = Properties.Resources.afd4c96562050955175ae117fff8e27f;
            ClientSize = new Size(1453, 748);
            Controls.Add(btnShowOrderForm);
            Name = "WelcomForm1";
            Text = "Welcome Form";
            ResumeLayout(false);
        }

        #endregion

        private Button btnShowOrderForm;
    }
}
