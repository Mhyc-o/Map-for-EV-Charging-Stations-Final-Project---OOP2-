namespace Map_for_EV_Charging_Stations__Final_Project___OOP2_
{
    partial class FormAccounts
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
            btnEVDriver = new Button();
            btnWorker = new Button();
            btnOwner = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveBorder;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(13, 9);
            label1.Name = "label1";
            label1.Size = new Size(329, 30);
            label1.TabIndex = 0;
            label1.Text = "Please Select Which One Are You.";
            // 
            // btnEVDriver
            // 
            btnEVDriver.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEVDriver.Location = new Point(119, 100);
            btnEVDriver.Name = "btnEVDriver";
            btnEVDriver.Size = new Size(121, 50);
            btnEVDriver.TabIndex = 1;
            btnEVDriver.Text = "Electric Vehicle Driver";
            btnEVDriver.UseVisualStyleBackColor = true;
            // 
            // btnWorker
            // 
            btnWorker.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWorker.Location = new Point(13, 43);
            btnWorker.Name = "btnWorker";
            btnWorker.Size = new Size(153, 51);
            btnWorker.TabIndex = 2;
            btnWorker.Text = "Staff Member of a Charging Station";
            btnWorker.UseVisualStyleBackColor = true;
            // 
            // btnOwner
            // 
            btnOwner.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOwner.Location = new Point(198, 43);
            btnOwner.Name = "btnOwner";
            btnOwner.Size = new Size(144, 51);
            btnOwner.TabIndex = 3;
            btnOwner.Text = "Owner of Charging Station";
            btnOwner.UseVisualStyleBackColor = true;
            // 
            // FormAccounts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(355, 168);
            Controls.Add(btnOwner);
            Controls.Add(btnWorker);
            Controls.Add(btnEVDriver);
            Controls.Add(label1);
            Name = "FormAccounts";
            Text = "Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEVDriver;
        private Button btnWorker;
        private Button btnOwner;
    }
}
