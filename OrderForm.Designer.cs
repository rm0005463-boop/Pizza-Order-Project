namespace Pizza_Project
{
    partial class OrderForm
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
            rbSmall = new RadioButton();
            rbLarg = new RadioButton();
            gbSize = new GroupBox();
            rbMeduim = new RadioButton();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            chbExtraChees = new CheckBox();
            chbOnion = new CheckBox();
            chbMushrooms = new CheckBox();
            chbGreenPeppers = new CheckBox();
            gbToppings = new GroupBox();
            chbTomatoes = new CheckBox();
            chbOlives = new CheckBox();
            pictureBox7 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox6 = new PictureBox();
            lbMakeYourPizza = new Label();
            rbThinCrust = new RadioButton();
            rbThinkCrust = new RadioButton();
            rbEatIn = new RadioButton();
            rbTakeOut = new RadioButton();
            gbWhereToEat = new GroupBox();
            bunOrderPizza = new Button();
            bunResetForm = new Button();
            lbPrice = new Label();
            gbTotalPrice = new GroupBox();
            lbToppingsOrder = new Label();
            lbCrustTypeOrder = new Label();
            lbWhereToEatOrder = new Label();
            lbWhereToEatsSummay = new Label();
            gbCrustType = new GroupBox();
            gbOrderSummart = new GroupBox();
            labSzieOrder = new Label();
            lbCrustSummary = new Label();
            lbToppingsSummary = new Label();
            lbSizeSummary = new Label();
            label1 = new Label();
            numericUpDown1 = new NumericUpDown();
            gbSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbToppings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            gbWhereToEat.SuspendLayout();
            gbTotalPrice.SuspendLayout();
            gbCrustType.SuspendLayout();
            gbOrderSummart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // rbSmall
            // 
            rbSmall.AutoSize = true;
            rbSmall.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbSmall.ForeColor = Color.Black;
            rbSmall.Location = new Point(34, 44);
            rbSmall.Name = "rbSmall";
            rbSmall.Size = new Size(92, 34);
            rbSmall.TabIndex = 0;
            rbSmall.Tag = "20";
            rbSmall.Text = "Small";
            rbSmall.UseVisualStyleBackColor = true;
            rbSmall.CheckedChanged += rbSmall_CheckedChanged_1;
            // 
            // rbLarg
            // 
            rbLarg.AutoSize = true;
            rbLarg.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbLarg.ForeColor = Color.Black;
            rbLarg.Location = new Point(34, 174);
            rbLarg.Name = "rbLarg";
            rbLarg.Size = new Size(93, 34);
            rbLarg.TabIndex = 1;
            rbLarg.Tag = "40";
            rbLarg.Text = "Large";
            rbLarg.UseVisualStyleBackColor = true;
            rbLarg.CheckedChanged += rbLarg_CheckedChanged;
            // 
            // gbSize
            // 
            gbSize.AccessibleRole = AccessibleRole.None;
            gbSize.BackColor = SystemColors.ButtonHighlight;
            gbSize.BackgroundImageLayout = ImageLayout.None;
            gbSize.Controls.Add(rbMeduim);
            gbSize.Controls.Add(pictureBox3);
            gbSize.Controls.Add(pictureBox2);
            gbSize.Controls.Add(pictureBox1);
            gbSize.Controls.Add(rbSmall);
            gbSize.Controls.Add(rbLarg);
            gbSize.FlatStyle = FlatStyle.Flat;
            gbSize.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSize.ForeColor = Color.ForestGreen;
            gbSize.Location = new Point(74, 156);
            gbSize.Name = "gbSize";
            gbSize.Size = new Size(271, 235);
            gbSize.TabIndex = 4;
            gbSize.TabStop = false;
            gbSize.Text = "Size";
            // 
            // rbMeduim
            // 
            rbMeduim.AutoSize = true;
            rbMeduim.Checked = true;
            rbMeduim.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbMeduim.ForeColor = Color.Black;
            rbMeduim.Location = new Point(34, 109);
            rbMeduim.Name = "rbMeduim";
            rbMeduim.Size = new Size(121, 34);
            rbMeduim.TabIndex = 8;
            rbMeduim.TabStop = true;
            rbMeduim.Tag = "30";
            rbMeduim.Text = "Meduim";
            rbMeduim.UseVisualStyleBackColor = true;
            rbMeduim.CheckedChanged += rbMeduim_CheckedChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.c9bb2ea45e352a44b37d49ec3cc25685;
            pictureBox3.Location = new Point(143, 151);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(122, 78);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.c9bb2ea45e352a44b37d49ec3cc25685;
            pictureBox2.Location = new Point(165, 91);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(85, 55);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.c9bb2ea45e352a44b37d49ec3cc25685;
            pictureBox1.Location = new Point(175, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // chbExtraChees
            // 
            chbExtraChees.AutoSize = true;
            chbExtraChees.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbExtraChees.ForeColor = Color.Black;
            chbExtraChees.Location = new Point(36, 129);
            chbExtraChees.Name = "chbExtraChees";
            chbExtraChees.RightToLeft = RightToLeft.No;
            chbExtraChees.Size = new Size(154, 34);
            chbExtraChees.TabIndex = 5;
            chbExtraChees.Tag = "5";
            chbExtraChees.Text = "Extra Chees";
            chbExtraChees.TextAlign = ContentAlignment.TopLeft;
            chbExtraChees.UseVisualStyleBackColor = true;
            chbExtraChees.CheckedChanged += chbExtraChees_CheckedChanged;
            // 
            // chbOnion
            // 
            chbOnion.AutoSize = true;
            chbOnion.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbOnion.ForeColor = Color.Black;
            chbOnion.Location = new Point(246, 129);
            chbOnion.Name = "chbOnion";
            chbOnion.Size = new Size(101, 34);
            chbOnion.TabIndex = 6;
            chbOnion.Tag = "5";
            chbOnion.Text = "Onion";
            chbOnion.UseVisualStyleBackColor = true;
            chbOnion.CheckedChanged += chbOnion_CheckedChanged;
            // 
            // chbMushrooms
            // 
            chbMushrooms.AutoSize = true;
            chbMushrooms.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbMushrooms.ForeColor = Color.Black;
            chbMushrooms.Location = new Point(33, 273);
            chbMushrooms.Name = "chbMushrooms";
            chbMushrooms.Size = new Size(156, 34);
            chbMushrooms.TabIndex = 7;
            chbMushrooms.Tag = "5";
            chbMushrooms.Text = "Mushrooms";
            chbMushrooms.UseVisualStyleBackColor = true;
            chbMushrooms.CheckedChanged += chbMushrooms_CheckedChanged;
            // 
            // chbGreenPeppers
            // 
            chbGreenPeppers.AutoSize = true;
            chbGreenPeppers.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbGreenPeppers.ForeColor = Color.Black;
            chbGreenPeppers.Location = new Point(449, 273);
            chbGreenPeppers.Name = "chbGreenPeppers";
            chbGreenPeppers.Size = new Size(184, 34);
            chbGreenPeppers.TabIndex = 9;
            chbGreenPeppers.Tag = "5";
            chbGreenPeppers.Text = "Green Peppers";
            chbGreenPeppers.UseVisualStyleBackColor = true;
            chbGreenPeppers.CheckedChanged += chbGreenPeppers_CheckedChanged;
            // 
            // gbToppings
            // 
            gbToppings.Controls.Add(chbTomatoes);
            gbToppings.Controls.Add(chbOlives);
            gbToppings.Controls.Add(chbGreenPeppers);
            gbToppings.Controls.Add(chbOnion);
            gbToppings.Controls.Add(chbMushrooms);
            gbToppings.Controls.Add(pictureBox7);
            gbToppings.Controls.Add(pictureBox5);
            gbToppings.Controls.Add(pictureBox8);
            gbToppings.Controls.Add(pictureBox4);
            gbToppings.Controls.Add(chbExtraChees);
            gbToppings.Controls.Add(pictureBox9);
            gbToppings.Controls.Add(pictureBox6);
            gbToppings.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbToppings.ForeColor = Color.ForestGreen;
            gbToppings.Location = new Point(448, 118);
            gbToppings.Name = "gbToppings";
            gbToppings.Size = new Size(631, 304);
            gbToppings.TabIndex = 11;
            gbToppings.TabStop = false;
            gbToppings.Text = "Toppings";
            // 
            // chbTomatoes
            // 
            chbTomatoes.AutoSize = true;
            chbTomatoes.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbTomatoes.ForeColor = Color.Black;
            chbTomatoes.Location = new Point(246, 273);
            chbTomatoes.Name = "chbTomatoes";
            chbTomatoes.Size = new Size(134, 34);
            chbTomatoes.TabIndex = 11;
            chbTomatoes.Tag = "5";
            chbTomatoes.Text = "Tomatoes";
            chbTomatoes.UseVisualStyleBackColor = true;
            chbTomatoes.CheckedChanged += chbTomatoes_CheckedChanged;
            // 
            // chbOlives
            // 
            chbOlives.AutoSize = true;
            chbOlives.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chbOlives.ForeColor = Color.Black;
            chbOlives.Location = new Point(449, 129);
            chbOlives.Name = "chbOlives";
            chbOlives.Size = new Size(100, 34);
            chbOlives.TabIndex = 12;
            chbOlives.Tag = "5";
            chbOlives.Text = "Olives";
            chbOlives.UseVisualStyleBackColor = true;
            chbOlives.CheckedChanged += chbOlives_CheckedChanged;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources._7d98be1210c5af3d8bd656105affb7e4;
            pictureBox7.Location = new Point(228, 179);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(151, 103);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 16;
            pictureBox7.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.e3efdb1fd88528f2e39450155e9ad54e;
            pictureBox5.Location = new Point(232, 36);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(151, 103);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources._945052303078639912;
            pictureBox8.Location = new Point(438, 36);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(151, 103);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 17;
            pictureBox8.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._9dd2a96a97c6823f372fd7dc5c7802ca;
            pictureBox4.Location = new Point(26, 179);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(151, 103);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 13;
            pictureBox4.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources._3a371b6e1267b29f5c464d741f3afed4;
            pictureBox9.Location = new Point(26, 36);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(151, 103);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 18;
            pictureBox9.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources._453e4b4d041d0b163afc900824e0909a;
            pictureBox6.Location = new Point(438, 179);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(151, 103);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 15;
            pictureBox6.TabStop = false;
            // 
            // lbMakeYourPizza
            // 
            lbMakeYourPizza.AutoSize = true;
            lbMakeYourPizza.Font = new Font("Sitka Small", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbMakeYourPizza.ForeColor = Color.Chocolate;
            lbMakeYourPizza.Location = new Point(366, -4);
            lbMakeYourPizza.Name = "lbMakeYourPizza";
            lbMakeYourPizza.Size = new Size(762, 104);
            lbMakeYourPizza.TabIndex = 12;
            lbMakeYourPizza.Text = "MAEK YOUR PIZZA";
            // 
            // rbThinCrust
            // 
            rbThinCrust.AutoSize = true;
            rbThinCrust.Checked = true;
            rbThinCrust.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbThinCrust.ForeColor = Color.Black;
            rbThinCrust.Location = new Point(15, 44);
            rbThinCrust.Name = "rbThinCrust";
            rbThinCrust.Size = new Size(140, 34);
            rbThinCrust.TabIndex = 13;
            rbThinCrust.TabStop = true;
            rbThinCrust.Text = "Thin Crust";
            rbThinCrust.UseVisualStyleBackColor = true;
            rbThinCrust.CheckedChanged += rbThinCrust_CheckedChanged;
            // 
            // rbThinkCrust
            // 
            rbThinkCrust.AutoSize = true;
            rbThinkCrust.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbThinkCrust.ForeColor = Color.Black;
            rbThinkCrust.Location = new Point(15, 93);
            rbThinkCrust.Name = "rbThinkCrust";
            rbThinkCrust.Size = new Size(152, 34);
            rbThinkCrust.TabIndex = 14;
            rbThinkCrust.Tag = "10";
            rbThinkCrust.Text = "Think Crust";
            rbThinkCrust.UseVisualStyleBackColor = true;
            rbThinkCrust.CheckedChanged += rbThinkCrust_CheckedChanged;
            // 
            // rbEatIn
            // 
            rbEatIn.AutoSize = true;
            rbEatIn.Checked = true;
            rbEatIn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbEatIn.ForeColor = Color.Black;
            rbEatIn.Location = new Point(36, 49);
            rbEatIn.Name = "rbEatIn";
            rbEatIn.Size = new Size(93, 34);
            rbEatIn.TabIndex = 16;
            rbEatIn.TabStop = true;
            rbEatIn.Text = "Eat In";
            rbEatIn.UseVisualStyleBackColor = true;
            rbEatIn.CheckedChanged += rbEatIn_CheckedChanged;
            // 
            // rbTakeOut
            // 
            rbTakeOut.AutoSize = true;
            rbTakeOut.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbTakeOut.ForeColor = Color.Black;
            rbTakeOut.Location = new Point(180, 49);
            rbTakeOut.Name = "rbTakeOut";
            rbTakeOut.Size = new Size(127, 34);
            rbTakeOut.TabIndex = 17;
            rbTakeOut.Text = "Take Out";
            rbTakeOut.UseVisualStyleBackColor = true;
            rbTakeOut.CheckedChanged += rbTakeOut_CheckedChanged;
            // 
            // gbWhereToEat
            // 
            gbWhereToEat.Controls.Add(rbEatIn);
            gbWhereToEat.Controls.Add(rbTakeOut);
            gbWhereToEat.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbWhereToEat.ForeColor = Color.ForestGreen;
            gbWhereToEat.Location = new Point(448, 484);
            gbWhereToEat.Name = "gbWhereToEat";
            gbWhereToEat.Size = new Size(328, 95);
            gbWhereToEat.TabIndex = 18;
            gbWhereToEat.TabStop = false;
            gbWhereToEat.Text = "Where To Eat";
            // 
            // bunOrderPizza
            // 
            bunOrderPizza.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bunOrderPizza.ForeColor = Color.Black;
            bunOrderPizza.Location = new Point(510, 638);
            bunOrderPizza.Name = "bunOrderPizza";
            bunOrderPizza.Size = new Size(207, 52);
            bunOrderPizza.TabIndex = 19;
            bunOrderPizza.Text = "Order Pizza";
            bunOrderPizza.UseVisualStyleBackColor = true;
            bunOrderPizza.Click += bunOrderPizza_Click;
            // 
            // bunResetForm
            // 
            bunResetForm.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bunResetForm.Location = new Point(790, 638);
            bunResetForm.Name = "bunResetForm";
            bunResetForm.Size = new Size(207, 52);
            bunResetForm.TabIndex = 20;
            bunResetForm.Text = "Reset Form";
            bunResetForm.UseVisualStyleBackColor = true;
            bunResetForm.Click += bunResetForm_Click;
            // 
            // lbPrice
            // 
            lbPrice.BackColor = Color.White;
            lbPrice.Font = new Font("Constantia", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbPrice.ForeColor = Color.ForestGreen;
            lbPrice.Location = new Point(50, 41);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(235, 121);
            lbPrice.TabIndex = 21;
            lbPrice.Text = "$0";
            
            // 
            // gbTotalPrice
            // 
            gbTotalPrice.Controls.Add(lbPrice);
            gbTotalPrice.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbTotalPrice.Location = new Point(1158, 548);
            gbTotalPrice.Name = "gbTotalPrice";
            gbTotalPrice.Size = new Size(285, 165);
            gbTotalPrice.TabIndex = 22;
            gbTotalPrice.TabStop = false;
            gbTotalPrice.Text = "Total Price:";
            // 
            // lbToppingsOrder
            // 
            lbToppingsOrder.AutoSize = true;
            lbToppingsOrder.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbToppingsOrder.Location = new Point(30, 112);
            lbToppingsOrder.Name = "lbToppingsOrder";
            lbToppingsOrder.Size = new Size(122, 30);
            lbToppingsOrder.TabIndex = 24;
            lbToppingsOrder.Text = "Toppings:";
            // 
            // lbCrustTypeOrder
            // 
            lbCrustTypeOrder.AutoSize = true;
            lbCrustTypeOrder.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCrustTypeOrder.Location = new Point(30, 286);
            lbCrustTypeOrder.Name = "lbCrustTypeOrder";
            lbCrustTypeOrder.Size = new Size(137, 30);
            lbCrustTypeOrder.TabIndex = 25;
            lbCrustTypeOrder.Text = "Crust Type:";
            // 
            // lbWhereToEatOrder
            // 
            lbWhereToEatOrder.AutoSize = true;
            lbWhereToEatOrder.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbWhereToEatOrder.Location = new Point(30, 329);
            lbWhereToEatOrder.Name = "lbWhereToEatOrder";
            lbWhereToEatOrder.Size = new Size(164, 30);
            lbWhereToEatOrder.TabIndex = 26;
            lbWhereToEatOrder.Text = "Where To Eat:";
            // 
            // lbWhereToEatsSummay
            // 
            lbWhereToEatsSummay.AutoSize = true;
            lbWhereToEatsSummay.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbWhereToEatsSummay.ForeColor = Color.Black;
            lbWhereToEatsSummay.Location = new Point(200, 329);
            lbWhereToEatsSummay.Name = "lbWhereToEatsSummay";
            lbWhereToEatsSummay.Size = new Size(68, 30);
            lbWhereToEatsSummay.TabIndex = 36;
            lbWhereToEatsSummay.Text = "Eat In";
            // 
            // gbCrustType
            // 
            gbCrustType.Controls.Add(rbThinCrust);
            gbCrustType.Controls.Add(rbThinkCrust);
            gbCrustType.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCrustType.ForeColor = Color.ForestGreen;
            gbCrustType.Location = new Point(74, 452);
            gbCrustType.Name = "gbCrustType";
            gbCrustType.Size = new Size(182, 137);
            gbCrustType.TabIndex = 28;
            gbCrustType.TabStop = false;
            gbCrustType.Text = "Crust Type";
            // 
            // gbOrderSummart
            // 
            gbOrderSummart.Controls.Add(labSzieOrder);
            gbOrderSummart.Controls.Add(lbCrustSummary);
            gbOrderSummart.Controls.Add(lbWhereToEatsSummay);
            gbOrderSummart.Controls.Add(lbToppingsSummary);
            gbOrderSummart.Controls.Add(lbSizeSummary);
            gbOrderSummart.Controls.Add(lbToppingsOrder);
            gbOrderSummart.Controls.Add(lbCrustTypeOrder);
            gbOrderSummart.Controls.Add(lbWhereToEatOrder);
            gbOrderSummart.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbOrderSummart.ForeColor = Color.ForestGreen;
            gbOrderSummart.ImeMode = ImeMode.NoControl;
            gbOrderSummart.Location = new Point(1095, 135);
            gbOrderSummart.Name = "gbOrderSummart";
            gbOrderSummart.Size = new Size(356, 376);
            gbOrderSummart.TabIndex = 37;
            gbOrderSummart.TabStop = false;
            gbOrderSummart.Text = "Order Summary";
            // 
            // labSzieOrder
            // 
            labSzieOrder.AutoSize = true;
            labSzieOrder.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labSzieOrder.ForeColor = Color.ForestGreen;
            labSzieOrder.Location = new Point(29, 65);
            labSzieOrder.Name = "labSzieOrder";
            labSzieOrder.Size = new Size(63, 30);
            labSzieOrder.TabIndex = 41;
            labSzieOrder.Text = "Size:";
            // 
            // lbCrustSummary
            // 
            lbCrustSummary.AutoSize = true;
            lbCrustSummary.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCrustSummary.ForeColor = Color.Black;
            lbCrustSummary.Location = new Point(163, 286);
            lbCrustSummary.Name = "lbCrustSummary";
            lbCrustSummary.Size = new Size(115, 30);
            lbCrustSummary.TabIndex = 38;
            lbCrustSummary.Text = "Thin Crust";
            // 
            // lbToppingsSummary
            // 
            lbToppingsSummary.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbToppingsSummary.ForeColor = Color.Black;
            lbToppingsSummary.Location = new Point(63, 164);
            lbToppingsSummary.Name = "lbToppingsSummary";
            lbToppingsSummary.Size = new Size(277, 123);
            lbToppingsSummary.TabIndex = 39;
            lbToppingsSummary.Text = "   No Toppings";
            // 
            // lbSizeSummary
            // 
            lbSizeSummary.AutoSize = true;
            lbSizeSummary.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbSizeSummary.ForeColor = Color.Black;
            lbSizeSummary.Location = new Point(98, 65);
            lbSizeSummary.Name = "lbSizeSummary";
            lbSizeSummary.Size = new Size(96, 30);
            lbSizeSummary.TabIndex = 40;
            lbSizeSummary.Text = "Meduim";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(74, 660);
            label1.Name = "label1";
            label1.Size = new Size(176, 30);
            label1.TabIndex = 38;
            label1.Text = "Pizza Number :";
         
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numericUpDown1.Location = new Point(256, 651);
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(127, 39);
            numericUpDown1.TabIndex = 39;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1455, 742);
            Controls.Add(numericUpDown1);
            Controls.Add(label1);
            Controls.Add(gbOrderSummart);
            Controls.Add(gbCrustType);
            Controls.Add(gbTotalPrice);
            Controls.Add(bunResetForm);
            Controls.Add(bunOrderPizza);
            Controls.Add(gbWhereToEat);
            Controls.Add(lbMakeYourPizza);
            Controls.Add(gbToppings);
            Controls.Add(gbSize);
            Name = "OrderForm";
            Tag = "0";
            Text = "OrderForm";
            Load += OrderForm_Load;
            gbSize.ResumeLayout(false);
            gbSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbToppings.ResumeLayout(false);
            gbToppings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            gbWhereToEat.ResumeLayout(false);
            gbWhereToEat.PerformLayout();
            gbTotalPrice.ResumeLayout(false);
            gbCrustType.ResumeLayout(false);
            gbCrustType.PerformLayout();
            gbOrderSummart.ResumeLayout(false);
            gbOrderSummart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbSmall;
        private RadioButton rbLarg;
        private GroupBox gbSize;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private CheckBox chbExtraChees;
        private CheckBox chbOnion;
        private CheckBox chbMushrooms;
        private CheckBox chbGreenPeppers;
        private GroupBox gbToppings;
        private Label lbMakeYourPizza;
        private CheckBox chbTomatoes;
        private RadioButton rbMeduim;
        private CheckBox chbOlives;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private RadioButton rbThinCrust;
        private RadioButton rbThinkCrust;
        private RadioButton rbEatIn;
        private RadioButton rbTakeOut;
        private GroupBox gbWhereToEat;
        private Button bunOrderPizza;
        private Button bunResetForm;
        private Label lbPrice;
        private GroupBox gbTotalPrice;
        private Label lbToppingsOrder;
        private Label lbCrustTypeOrder;
        private Label lbWhereToEatOrder;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lbSizeSummary;
        private Label lbWhereToEatsSummay;
        private GroupBox gbCrustType;
        private GroupBox gbOrderSummart;
        private Label lbCrustSummary;
        private Label lbToppingsSummary;
        private Label labSzieOrder;
        private Label label1;
        private NumericUpDown numericUpDown1;
    }
}