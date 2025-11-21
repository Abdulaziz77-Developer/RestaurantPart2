namespace Restaurant_Part_2
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            NewRequest = new Button();
            drinks = new ComboBox();
            amountEgg = new TextBox();
            amountChicken = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SendToCook = new Button();
            label3 = new Label();
            label4 = new Label();
            ServeFoodToCustomer = new Button();
            label5 = new Label();
            orderList = new ListBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NewRequest);
            groupBox1.Controls.Add(drinks);
            groupBox1.Controls.Add(amountEgg);
            groupBox1.Controls.Add(amountChicken);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(12, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(616, 251);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Menu";
            // 
            // NewRequest
            // 
            NewRequest.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NewRequest.Location = new Point(40, 186);
            NewRequest.Name = "NewRequest";
            NewRequest.Size = new Size(546, 48);
            NewRequest.TabIndex = 6;
            NewRequest.Text = "Send all Cutomer to the Cook";
            NewRequest.UseVisualStyleBackColor = true;
            NewRequest.Click += NewRequest_Click;
            // 
            // drinks
            // 
            drinks.FormattingEnabled = true;
            drinks.Location = new Point(395, 78);
            drinks.Name = "drinks";
            drinks.Size = new Size(176, 45);
            drinks.TabIndex = 1;
            // 
            // amountEgg
            // 
            amountEgg.Location = new Point(303, 127);
            amountEgg.Name = "amountEgg";
            amountEgg.Size = new Size(51, 43);
            amountEgg.TabIndex = 3;
            // 
            // amountChicken
            // 
            amountChicken.Location = new Point(303, 78);
            amountChicken.Name = "amountChicken";
            amountChicken.Size = new Size(51, 43);
            amountChicken.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 123);
            label2.Name = "label2";
            label2.Size = new Size(224, 38);
            label2.TabIndex = 2;
            label2.Text = "How many Egg ?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 69);
            label1.Name = "label1";
            label1.Size = new Size(276, 38);
            label1.TabIndex = 1;
            label1.Text = "How many Chicken ?";
            // 
            // SendToCook
            // 
            SendToCook.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SendToCook.Location = new Point(52, 293);
            SendToCook.Name = "SendToCook";
            SendToCook.Size = new Size(546, 48);
            SendToCook.TabIndex = 5;
            SendToCook.Text = "Send all Cutomer to the Cook";
            SendToCook.UseVisualStyleBackColor = true;
            SendToCook.Click += SendToCook_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(12, 360);
            label3.Name = "label3";
            label3.Size = new Size(114, 28);
            label3.TabIndex = 6;
            label3.Text = "Egg Quality";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(132, 360);
            label4.Name = "label4";
            label4.Size = new Size(23, 28);
            label4.TabIndex = 7;
            label4.Text = "0";
            // 
            // ServeFoodToCustomer
            // 
            ServeFoodToCustomer.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ServeFoodToCustomer.Location = new Point(52, 391);
            ServeFoodToCustomer.Name = "ServeFoodToCustomer";
            ServeFoodToCustomer.Size = new Size(546, 44);
            ServeFoodToCustomer.TabIndex = 8;
            ServeFoodToCustomer.Text = "Serve prepared Food to the Customer ";
            ServeFoodToCustomer.UseVisualStyleBackColor = true;
            ServeFoodToCustomer.Click += ServeFoodToCustomer_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(12, 454);
            label5.Name = "label5";
            label5.Size = new Size(72, 28);
            label5.TabIndex = 9;
            label5.Text = "Results";
            // 
            // orderList
            // 
            orderList.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            orderList.FormattingEnabled = true;
            orderList.ItemHeight = 31;
            orderList.Location = new Point(67, 485);
            orderList.Name = "orderList";
            orderList.Size = new Size(531, 159);
            orderList.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(675, 675);
            Controls.Add(orderList);
            Controls.Add(label5);
            Controls.Add(ServeFoodToCustomer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(SendToCook);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Restaurant";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox amountChicken;
        private Label label2;
        private Label label1;
        private TextBox amountEgg;
        private ComboBox drinks;
        private Button SendToCook;
        private Label label3;
        private Label label4;
        private Button ServeFoodToCustomer;
        private Label label5;
        private ListBox orderList;
        private Button NewRequest;
    }
}
