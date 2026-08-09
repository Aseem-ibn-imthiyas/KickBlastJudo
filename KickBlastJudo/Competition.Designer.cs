namespace KickBlastJudo
{
    partial class Competition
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
            this.TB_Location = new System.Windows.Forms.TextBox();
            this.DGV_Competition = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_CompetitionName = new System.Windows.Forms.TextBox();
            this.Btn_Update = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.Btn_Delete = new System.Windows.Forms.Button();
            this.Panel_Customer = new System.Windows.Forms.Panel();
            this.Btn_Insert = new System.Windows.Forms.Button();
            this.CB_HostingCoach = new System.Windows.Forms.ComboBox();
            this.DTP_StartDate = new System.Windows.Forms.DateTimePicker();
            this.DTP_EndDate = new System.Windows.Forms.DateTimePicker();
            this.DTP_StartTime = new System.Windows.Forms.DateTimePicker();
            this.DTP_EndTime = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Competition)).BeginInit();
            this.Panel_Customer.SuspendLayout();
            this.SuspendLayout();
            // 
            // TB_Location
            // 
            this.TB_Location.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_Location.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_Location.Location = new System.Drawing.Point(768, 139);
            this.TB_Location.Name = "TB_Location";
            this.TB_Location.Size = new System.Drawing.Size(243, 30);
            this.TB_Location.TabIndex = 34;
            this.TB_Location.TextChanged += new System.EventHandler(this.TB_Location_TextChanged);
            // 
            // DGV_Competition
            // 
            this.DGV_Competition.AllowUserToAddRows = false;
            this.DGV_Competition.AllowUserToDeleteRows = false;
            this.DGV_Competition.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Competition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Competition.Location = new System.Drawing.Point(54, 273);
            this.DGV_Competition.Name = "DGV_Competition";
            this.DGV_Competition.ReadOnly = true;
            this.DGV_Competition.RowHeadersWidth = 51;
            this.DGV_Competition.RowTemplate.Height = 24;
            this.DGV_Competition.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Competition.Size = new System.Drawing.Size(926, 236);
            this.DGV_Competition.TabIndex = 29;
            this.DGV_Competition.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Competition_CellClick);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(536, 130);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 33);
            this.label2.TabIndex = 24;
            this.label2.Text = "Location";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label7.Location = new System.Drawing.Point(536, 78);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(219, 33);
            this.label7.TabIndex = 25;
            this.label7.Text = "End Time";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label6.Location = new System.Drawing.Point(536, 26);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(219, 33);
            this.label6.TabIndex = 24;
            this.label6.Text = "Start Time";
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
            this.label5.Text = "End Date";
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
            this.label4.Text = "Start Date";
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
            this.label3.Text = "Hosting Coach";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label1.Location = new System.Drawing.Point(19, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 33);
            this.label1.TabIndex = 20;
            this.label1.Text = "Competition Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TB_CompetitionName
            // 
            this.TB_CompetitionName.BackColor = System.Drawing.SystemColors.Menu;
            this.TB_CompetitionName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.TB_CompetitionName.Location = new System.Drawing.Point(267, 29);
            this.TB_CompetitionName.Name = "TB_CompetitionName";
            this.TB_CompetitionName.Size = new System.Drawing.Size(243, 30);
            this.TB_CompetitionName.TabIndex = 12;
            this.TB_CompetitionName.TextChanged += new System.EventHandler(this.TB_CompetitionName_TextChanged);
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
            // Panel_Customer
            // 
            this.Panel_Customer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(102)))));
            this.Panel_Customer.Controls.Add(this.DTP_EndTime);
            this.Panel_Customer.Controls.Add(this.DTP_StartTime);
            this.Panel_Customer.Controls.Add(this.DTP_EndDate);
            this.Panel_Customer.Controls.Add(this.DTP_StartDate);
            this.Panel_Customer.Controls.Add(this.CB_HostingCoach);
            this.Panel_Customer.Controls.Add(this.TB_Location);
            this.Panel_Customer.Controls.Add(this.DGV_Competition);
            this.Panel_Customer.Controls.Add(this.label2);
            this.Panel_Customer.Controls.Add(this.label7);
            this.Panel_Customer.Controls.Add(this.label6);
            this.Panel_Customer.Controls.Add(this.label5);
            this.Panel_Customer.Controls.Add(this.label4);
            this.Panel_Customer.Controls.Add(this.label3);
            this.Panel_Customer.Controls.Add(this.label1);
            this.Panel_Customer.Controls.Add(this.TB_CompetitionName);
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
            // CB_HostingCoach
            // 
            this.CB_HostingCoach.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_HostingCoach.FormattingEnabled = true;
            this.CB_HostingCoach.Location = new System.Drawing.Point(267, 84);
            this.CB_HostingCoach.Name = "CB_HostingCoach";
            this.CB_HostingCoach.Size = new System.Drawing.Size(243, 31);
            this.CB_HostingCoach.TabIndex = 39;
            this.CB_HostingCoach.SelectedIndexChanged += new System.EventHandler(this.CB_HostingCoach_SelectedIndexChanged);
            // 
            // DTP_StartDate
            // 
            this.DTP_StartDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_StartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTP_StartDate.Location = new System.Drawing.Point(267, 136);
            this.DTP_StartDate.Name = "DTP_StartDate";
            this.DTP_StartDate.Size = new System.Drawing.Size(243, 30);
            this.DTP_StartDate.TabIndex = 40;
            this.DTP_StartDate.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_StartDate.ValueChanged += new System.EventHandler(this.DTP_StartDate_ValueChanged);
            // 
            // DTP_EndDate
            // 
            this.DTP_EndDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_EndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTP_EndDate.Location = new System.Drawing.Point(267, 188);
            this.DTP_EndDate.Name = "DTP_EndDate";
            this.DTP_EndDate.Size = new System.Drawing.Size(243, 30);
            this.DTP_EndDate.TabIndex = 41;
            this.DTP_EndDate.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_EndDate.ValueChanged += new System.EventHandler(this.DTP_EndDate_ValueChanged);
            // 
            // DTP_StartTime
            // 
            this.DTP_StartTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_StartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTP_StartTime.Location = new System.Drawing.Point(768, 29);
            this.DTP_StartTime.Name = "DTP_StartTime";
            this.DTP_StartTime.ShowUpDown = true;
            this.DTP_StartTime.Size = new System.Drawing.Size(243, 30);
            this.DTP_StartTime.TabIndex = 41;
            this.DTP_StartTime.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_StartTime.ValueChanged += new System.EventHandler(this.DTP_StartTime_ValueChanged);
            // 
            // DTP_EndTime
            // 
            this.DTP_EndTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTP_EndTime.Location = new System.Drawing.Point(768, 81);
            this.DTP_EndTime.Name = "DTP_EndTime";
            this.DTP_EndTime.ShowUpDown = true;
            this.DTP_EndTime.Size = new System.Drawing.Size(243, 30);
            this.DTP_EndTime.TabIndex = 41;
            this.DTP_EndTime.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_EndTime.ValueChanged += new System.EventHandler(this.DTP_EndTime_ValueChanged);
            // 
            // Competition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.Panel_Customer);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Competition";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Competition Management";
            this.Load += new System.EventHandler(this.Competition_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Competition)).EndInit();
            this.Panel_Customer.ResumeLayout(false);
            this.Panel_Customer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox TB_Location;
        private System.Windows.Forms.DataGridView DGV_Competition;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_CompetitionName;
        private System.Windows.Forms.Button Btn_Update;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Button Btn_Delete;
        private System.Windows.Forms.Panel Panel_Customer;
        private System.Windows.Forms.Button Btn_Insert;
        private System.Windows.Forms.DateTimePicker DTP_EndTime;
        private System.Windows.Forms.DateTimePicker DTP_StartTime;
        private System.Windows.Forms.DateTimePicker DTP_EndDate;
        private System.Windows.Forms.DateTimePicker DTP_StartDate;
        private System.Windows.Forms.ComboBox CB_HostingCoach;
    }
}