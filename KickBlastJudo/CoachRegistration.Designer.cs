namespace KickBlastJudo
{
    partial class CoachRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoachRegistration));
            this.CB_Gender = new System.Windows.Forms.ComboBox();
            this.DTP_DOB = new System.Windows.Forms.DateTimePicker();
            this.TB_Email = new System.Windows.Forms.TextBox();
            this.TB_NIC = new System.Windows.Forms.TextBox();
            this.TB_Age = new System.Windows.Forms.TextBox();
            this.RTB_Address = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.DGV_Coach = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_Phone = new System.Windows.Forms.TextBox();
            this.TB_CoachName = new System.Windows.Forms.TextBox();
            this.Btn_Update = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.Panel_Customer = new System.Windows.Forms.Panel();
            this.Btn_Delete = new System.Windows.Forms.Button();
            this.Btn_Insert = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.CB_Specialization = new System.Windows.Forms.ComboBox();
            this.NUM_Experience = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.TB_Salary = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Coach)).BeginInit();
            this.Panel_Customer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUM_Experience)).BeginInit();
            this.SuspendLayout();
            // 
            // CB_Gender
            // 
            this.CB_Gender.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_Gender.FormattingEnabled = true;
            this.CB_Gender.Location = new System.Drawing.Point(768, 32);
            this.CB_Gender.Name = "CB_Gender";
            this.CB_Gender.Size = new System.Drawing.Size(243, 31);
            this.CB_Gender.TabIndex = 38;
            this.CB_Gender.SelectedIndexChanged += new System.EventHandler(this.CB_Gender_SelectedIndexChanged);
            // 
            // DTP_DOB
            // 
            this.DTP_DOB.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_DOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTP_DOB.Location = new System.Drawing.Point(251, 240);
            this.DTP_DOB.Name = "DTP_DOB";
            this.DTP_DOB.Size = new System.Drawing.Size(243, 30);
            this.DTP_DOB.TabIndex = 37;
            this.DTP_DOB.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_DOB.ValueChanged += new System.EventHandler(this.DTP_DOB_ValueChanged);
            // 
            // TB_Email
            // 
            this.TB_Email.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_Email.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_Email.Location = new System.Drawing.Point(251, 82);
            this.TB_Email.Name = "TB_Email";
            this.TB_Email.Size = new System.Drawing.Size(243, 30);
            this.TB_Email.TabIndex = 34;
            this.TB_Email.TextChanged += new System.EventHandler(this.TB_Email_TextChanged);
            // 
            // TB_NIC
            // 
            this.TB_NIC.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_NIC.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_NIC.Location = new System.Drawing.Point(251, 188);
            this.TB_NIC.Name = "TB_NIC";
            this.TB_NIC.Size = new System.Drawing.Size(243, 30);
            this.TB_NIC.TabIndex = 34;
            this.TB_NIC.TextChanged += new System.EventHandler(this.TB_NIC_TextChanged);
            // 
            // TB_Age
            // 
            this.TB_Age.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_Age.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_Age.Location = new System.Drawing.Point(251, 291);
            this.TB_Age.Name = "TB_Age";
            this.TB_Age.Size = new System.Drawing.Size(243, 30);
            this.TB_Age.TabIndex = 34;
            this.TB_Age.TextChanged += new System.EventHandler(this.TB_Age_TextChanged);
            // 
            // RTB_Address
            // 
            this.RTB_Address.BackColor = System.Drawing.SystemColors.Menu;
            this.RTB_Address.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.RTB_Address.Location = new System.Drawing.Point(768, 85);
            this.RTB_Address.Name = "RTB_Address";
            this.RTB_Address.Size = new System.Drawing.Size(243, 30);
            this.RTB_Address.TabIndex = 34;
            this.RTB_Address.TextChanged += new System.EventHandler(this.RTB_Address_TextChanged);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label8.Location = new System.Drawing.Point(536, 79);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(219, 33);
            this.label8.TabIndex = 25;
            this.label8.Text = "Address";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DGV_Coach
            // 
            this.DGV_Coach.AllowUserToAddRows = false;
            this.DGV_Coach.AllowUserToDeleteRows = false;
            this.DGV_Coach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Coach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Coach.Location = new System.Drawing.Point(55, 350);
            this.DGV_Coach.Name = "DGV_Coach";
            this.DGV_Coach.ReadOnly = true;
            this.DGV_Coach.RowHeadersWidth = 51;
            this.DGV_Coach.RowTemplate.Height = 24;
            this.DGV_Coach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Coach.Size = new System.Drawing.Size(926, 175);
            this.DGV_Coach.TabIndex = 29;
            this.DGV_Coach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Coach_CellClick);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(536, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 33);
            this.label2.TabIndex = 24;
            this.label2.Text = "Gender";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label7.Location = new System.Drawing.Point(19, 289);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(219, 33);
            this.label7.TabIndex = 25;
            this.label7.Text = "Age";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label6.Location = new System.Drawing.Point(19, 237);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(219, 33);
            this.label6.TabIndex = 24;
            this.label6.Text = "Date Of Birth";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label5.Location = new System.Drawing.Point(19, 182);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(219, 33);
            this.label5.TabIndex = 23;
            this.label5.Text = "NIC";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label4.Location = new System.Drawing.Point(19, 130);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(219, 33);
            this.label4.TabIndex = 22;
            this.label4.Text = "Phone";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label3.Location = new System.Drawing.Point(19, 78);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(219, 33);
            this.label3.TabIndex = 21;
            this.label3.Text = "Email";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label1.Location = new System.Drawing.Point(19, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 33);
            this.label1.TabIndex = 20;
            this.label1.Text = "Coach Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TB_Phone
            // 
            this.TB_Phone.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_Phone.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_Phone.Location = new System.Drawing.Point(251, 135);
            this.TB_Phone.Name = "TB_Phone";
            this.TB_Phone.Size = new System.Drawing.Size(243, 30);
            this.TB_Phone.TabIndex = 14;
            this.TB_Phone.TextChanged += new System.EventHandler(this.TB_Phone_TextChanged);
            // 
            // TB_CoachName
            // 
            this.TB_CoachName.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_CoachName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_CoachName.Location = new System.Drawing.Point(251, 29);
            this.TB_CoachName.Name = "TB_CoachName";
            this.TB_CoachName.Size = new System.Drawing.Size(243, 30);
            this.TB_CoachName.TabIndex = 12;
            this.TB_CoachName.TextChanged += new System.EventHandler(this.TB_CoachName_TextChanged);
            // 
            // Btn_Update
            // 
            this.Btn_Update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Update.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Update.Location = new System.Drawing.Point(312, 549);
            this.Btn_Update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Update.Name = "Btn_Update";
            this.Btn_Update.Size = new System.Drawing.Size(173, 57);
            this.Btn_Update.TabIndex = 9;
            this.Btn_Update.Text = "Update";
            this.Btn_Update.UseVisualStyleBackColor = false;
            this.Btn_Update.Click += new System.EventHandler(this.Btn_Update_Click);
            // 
            // BTN_Clear
            // 
            this.BTN_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.BTN_Clear.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.BTN_Clear.Location = new System.Drawing.Point(768, 549);
            this.BTN_Clear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BTN_Clear.Name = "BTN_Clear";
            this.BTN_Clear.Size = new System.Drawing.Size(173, 57);
            this.BTN_Clear.TabIndex = 10;
            this.BTN_Clear.Text = "Clear";
            this.BTN_Clear.UseVisualStyleBackColor = false;
            this.BTN_Clear.Click += new System.EventHandler(this.BTN_Clear_Click);
            // 
            // Panel_Customer
            // 
            this.Panel_Customer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(102)))));
            this.Panel_Customer.Controls.Add(this.NUM_Experience);
            this.Panel_Customer.Controls.Add(this.CB_Specialization);
            this.Panel_Customer.Controls.Add(this.CB_Gender);
            this.Panel_Customer.Controls.Add(this.DTP_DOB);
            this.Panel_Customer.Controls.Add(this.TB_Email);
            this.Panel_Customer.Controls.Add(this.TB_NIC);
            this.Panel_Customer.Controls.Add(this.TB_Salary);
            this.Panel_Customer.Controls.Add(this.TB_Age);
            this.Panel_Customer.Controls.Add(this.RTB_Address);
            this.Panel_Customer.Controls.Add(this.label8);
            this.Panel_Customer.Controls.Add(this.label10);
            this.Panel_Customer.Controls.Add(this.label9);
            this.Panel_Customer.Controls.Add(this.DGV_Coach);
            this.Panel_Customer.Controls.Add(this.label11);
            this.Panel_Customer.Controls.Add(this.label2);
            this.Panel_Customer.Controls.Add(this.label7);
            this.Panel_Customer.Controls.Add(this.label6);
            this.Panel_Customer.Controls.Add(this.label5);
            this.Panel_Customer.Controls.Add(this.label4);
            this.Panel_Customer.Controls.Add(this.label3);
            this.Panel_Customer.Controls.Add(this.label1);
            this.Panel_Customer.Controls.Add(this.TB_Phone);
            this.Panel_Customer.Controls.Add(this.TB_CoachName);
            this.Panel_Customer.Controls.Add(this.Btn_Update);
            this.Panel_Customer.Controls.Add(this.BTN_Clear);
            this.Panel_Customer.Controls.Add(this.Btn_Delete);
            this.Panel_Customer.Controls.Add(this.Btn_Insert);
            this.Panel_Customer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Customer.Location = new System.Drawing.Point(0, 0);
            this.Panel_Customer.Name = "Panel_Customer";
            this.Panel_Customer.Size = new System.Drawing.Size(1035, 632);
            this.Panel_Customer.TabIndex = 10;
            // 
            // Btn_Delete
            // 
            this.Btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Delete.Location = new System.Drawing.Point(540, 549);
            this.Btn_Delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Delete.Name = "Btn_Delete";
            this.Btn_Delete.Size = new System.Drawing.Size(173, 57);
            this.Btn_Delete.TabIndex = 10;
            this.Btn_Delete.Text = "Delete";
            this.Btn_Delete.UseVisualStyleBackColor = false;
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            // 
            // Btn_Insert
            // 
            this.Btn_Insert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Insert.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Insert.Location = new System.Drawing.Point(84, 549);
            this.Btn_Insert.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Insert.Name = "Btn_Insert";
            this.Btn_Insert.Size = new System.Drawing.Size(173, 57);
            this.Btn_Insert.TabIndex = 8;
            this.Btn_Insert.Text = "Insert";
            this.Btn_Insert.UseVisualStyleBackColor = false;
            this.Btn_Insert.Click += new System.EventHandler(this.Btn_Insert_Click);
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label9.Location = new System.Drawing.Point(536, 130);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(219, 33);
            this.label9.TabIndex = 24;
            this.label9.Text = "Specialization";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CB_Specialization
            // 
            this.CB_Specialization.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_Specialization.FormattingEnabled = true;
            this.CB_Specialization.Location = new System.Drawing.Point(768, 136);
            this.CB_Specialization.Name = "CB_Specialization";
            this.CB_Specialization.Size = new System.Drawing.Size(243, 31);
            this.CB_Specialization.TabIndex = 38;
            this.CB_Specialization.SelectedIndexChanged += new System.EventHandler(this.CB_Specialization_SelectedIndexChanged);
            // 
            // NUM_Experience
            // 
            this.NUM_Experience.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.NUM_Experience.Location = new System.Drawing.Point(768, 188);
            this.NUM_Experience.Name = "NUM_Experience";
            this.NUM_Experience.Size = new System.Drawing.Size(243, 30);
            this.NUM_Experience.TabIndex = 39;
            this.NUM_Experience.ValueChanged += new System.EventHandler(this.NUM_Experience_ValueChanged);
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label10.Location = new System.Drawing.Point(536, 183);
            this.label10.Margin = new System.Windows.Forms.Padding(0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(219, 33);
            this.label10.TabIndex = 24;
            this.label10.Text = "Experience Years";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label11.Location = new System.Drawing.Point(536, 237);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(219, 33);
            this.label11.TabIndex = 25;
            this.label11.Text = "Salary";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TB_Salary
            // 
            this.TB_Salary.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_Salary.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_Salary.Location = new System.Drawing.Point(768, 243);
            this.TB_Salary.Name = "TB_Salary";
            this.TB_Salary.Size = new System.Drawing.Size(243, 30);
            this.TB_Salary.TabIndex = 34;
            this.TB_Salary.TextChanged += new System.EventHandler(this.TB_Salary_TextChanged);
            // 
            // CoachRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.Panel_Customer);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CoachRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coach Registration";
            this.Load += new System.EventHandler(this.CoachRegistration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Coach)).EndInit();
            this.Panel_Customer.ResumeLayout(false);
            this.Panel_Customer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUM_Experience)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox CB_Gender;
        private System.Windows.Forms.DateTimePicker DTP_DOB;
        private System.Windows.Forms.TextBox TB_Email;
        private System.Windows.Forms.TextBox TB_NIC;
        private System.Windows.Forms.TextBox TB_Age;
        private System.Windows.Forms.TextBox RTB_Address;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView DGV_Coach;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_Phone;
        private System.Windows.Forms.TextBox TB_CoachName;
        private System.Windows.Forms.Button Btn_Update;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Panel Panel_Customer;
        private System.Windows.Forms.Button Btn_Delete;
        private System.Windows.Forms.Button Btn_Insert;
        private System.Windows.Forms.NumericUpDown NUM_Experience;
        private System.Windows.Forms.ComboBox CB_Specialization;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox TB_Salary;
        private System.Windows.Forms.Label label11;
    }
}