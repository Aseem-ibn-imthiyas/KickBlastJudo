namespace KickBlastJudo.Class
{
    partial class Reports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reports));
            this.DGV_Report = new System.Windows.Forms.DataGridView();
            this.LBL_TotalAthletes = new System.Windows.Forms.Label();
            this.Panel_Customer = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LBL_TotalIncome = new System.Windows.Forms.Label();
            this.BTN_Export = new System.Windows.Forms.Button();
            this.Btn_Refresh = new System.Windows.Forms.Button();
            this.CB_ReportType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CB_Athlete = new System.Windows.Forms.ComboBox();
            this.Btn_Generate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Report)).BeginInit();
            this.Panel_Customer.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGV_Report
            // 
            this.DGV_Report.AllowUserToAddRows = false;
            this.DGV_Report.AllowUserToDeleteRows = false;
            this.DGV_Report.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Report.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Report.Location = new System.Drawing.Point(51, 359);
            this.DGV_Report.Name = "DGV_Report";
            this.DGV_Report.ReadOnly = true;
            this.DGV_Report.RowHeadersWidth = 51;
            this.DGV_Report.RowTemplate.Height = 24;
            this.DGV_Report.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Report.Size = new System.Drawing.Size(926, 237);
            this.DGV_Report.TabIndex = 29;
            // 
            // LBL_TotalAthletes
            // 
            this.LBL_TotalAthletes.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TotalAthletes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TotalAthletes.Location = new System.Drawing.Point(409, 279);
            this.LBL_TotalAthletes.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TotalAthletes.Name = "LBL_TotalAthletes";
            this.LBL_TotalAthletes.Size = new System.Drawing.Size(85, 33);
            this.LBL_TotalAthletes.TabIndex = 21;
            this.LBL_TotalAthletes.Text = "0";
            this.LBL_TotalAthletes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Panel_Customer
            // 
            this.Panel_Customer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(102)))));
            this.Panel_Customer.Controls.Add(this.CB_Athlete);
            this.Panel_Customer.Controls.Add(this.CB_ReportType);
            this.Panel_Customer.Controls.Add(this.DGV_Report);
            this.Panel_Customer.Controls.Add(this.label2);
            this.Panel_Customer.Controls.Add(this.label4);
            this.Panel_Customer.Controls.Add(this.label3);
            this.Panel_Customer.Controls.Add(this.label1);
            this.Panel_Customer.Controls.Add(this.LBL_TotalIncome);
            this.Panel_Customer.Controls.Add(this.LBL_TotalAthletes);
            this.Panel_Customer.Controls.Add(this.BTN_Export);
            this.Panel_Customer.Controls.Add(this.Btn_Generate);
            this.Panel_Customer.Controls.Add(this.Btn_Refresh);
            this.Panel_Customer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Customer.Location = new System.Drawing.Point(0, 0);
            this.Panel_Customer.Name = "Panel_Customer";
            this.Panel_Customer.Size = new System.Drawing.Size(1035, 632);
            this.Panel_Customer.TabIndex = 10;
            this.Panel_Customer.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Customer_Paint);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label2.Location = new System.Drawing.Point(530, 279);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 33);
            this.label2.TabIndex = 22;
            this.label2.Text = "Total Income :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(199, 279);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 33);
            this.label1.TabIndex = 21;
            this.label1.Text = "Total Atheletes :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LBL_TotalIncome
            // 
            this.LBL_TotalIncome.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TotalIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TotalIncome.Location = new System.Drawing.Point(716, 280);
            this.LBL_TotalIncome.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TotalIncome.Name = "LBL_TotalIncome";
            this.LBL_TotalIncome.Size = new System.Drawing.Size(96, 33);
            this.LBL_TotalIncome.TabIndex = 21;
            this.LBL_TotalIncome.Text = "0";
            this.LBL_TotalIncome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BTN_Export
            // 
            this.BTN_Export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.BTN_Export.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.BTN_Export.Location = new System.Drawing.Point(659, 146);
            this.BTN_Export.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BTN_Export.Name = "BTN_Export";
            this.BTN_Export.Size = new System.Drawing.Size(153, 57);
            this.BTN_Export.TabIndex = 10;
            this.BTN_Export.Text = "Export";
            this.BTN_Export.UseVisualStyleBackColor = false;
            this.BTN_Export.Click += new System.EventHandler(this.BTN_Export_Click);
            // 
            // Btn_Refresh
            // 
            this.Btn_Refresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Refresh.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Refresh.Location = new System.Drawing.Point(453, 146);
            this.Btn_Refresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Refresh.Name = "Btn_Refresh";
            this.Btn_Refresh.Size = new System.Drawing.Size(153, 57);
            this.Btn_Refresh.TabIndex = 10;
            this.Btn_Refresh.Text = "Refresh";
            this.Btn_Refresh.UseVisualStyleBackColor = false;
            this.Btn_Refresh.Click += new System.EventHandler(this.Btn_Refresh_Click);
            // 
            // CB_ReportType
            // 
            this.CB_ReportType.FormattingEnabled = true;
            this.CB_ReportType.Location = new System.Drawing.Point(244, 47);
            this.CB_ReportType.Name = "CB_ReportType";
            this.CB_ReportType.Size = new System.Drawing.Size(243, 27);
            this.CB_ReportType.TabIndex = 33;
            this.CB_ReportType.SelectedIndexChanged += new System.EventHandler(this.CB_ReportType_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label3.Location = new System.Drawing.Point(25, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(207, 33);
            this.label3.TabIndex = 21;
            this.label3.Text = "Report Type";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(540, 42);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(207, 33);
            this.label4.TabIndex = 21;
            this.label4.Text = "Athlete Name";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CB_Athlete
            // 
            this.CB_Athlete.FormattingEnabled = true;
            this.CB_Athlete.Location = new System.Drawing.Point(759, 49);
            this.CB_Athlete.Name = "CB_Athlete";
            this.CB_Athlete.Size = new System.Drawing.Size(243, 27);
            this.CB_Athlete.TabIndex = 33;
            this.CB_Athlete.SelectedIndexChanged += new System.EventHandler(this.CB_Athlete_SelectedIndexChanged);
            // 
            // Btn_Generate
            // 
            this.Btn_Generate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Generate.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Generate.Location = new System.Drawing.Point(247, 146);
            this.Btn_Generate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Generate.Name = "Btn_Generate";
            this.Btn_Generate.Size = new System.Drawing.Size(153, 57);
            this.Btn_Generate.TabIndex = 10;
            this.Btn_Generate.Text = "Generate";
            this.Btn_Generate.UseVisualStyleBackColor = false;
            // 
            // Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.Panel_Customer);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Reports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.Reports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Report)).EndInit();
            this.Panel_Customer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView DGV_Report;
        private System.Windows.Forms.Label LBL_TotalAthletes;
        private System.Windows.Forms.Panel Panel_Customer;
        private System.Windows.Forms.Button BTN_Export;
        private System.Windows.Forms.Button Btn_Refresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LBL_TotalIncome;
        private System.Windows.Forms.ComboBox CB_ReportType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CB_Athlete;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Btn_Generate;
    }
}