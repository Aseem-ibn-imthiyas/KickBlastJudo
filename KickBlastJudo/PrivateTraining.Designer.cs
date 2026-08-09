namespace KickBlastJudo
{
    partial class PrivateTraining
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
            this.Panel_Customer = new System.Windows.Forms.Panel();
            this.NUM_Hours = new System.Windows.Forms.NumericUpDown();
            this.CB_Month = new System.Windows.Forms.ComboBox();
            this.CB_Coach = new System.Windows.Forms.ComboBox();
            this.CB_Athlete = new System.Windows.Forms.ComboBox();
            this.DGV_PrivateTraining = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Btn_Update = new System.Windows.Forms.Button();
            this.BTN_Clear = new System.Windows.Forms.Button();
            this.Btn_Delete = new System.Windows.Forms.Button();
            this.Btn_Insert = new System.Windows.Forms.Button();
            this.Panel_Customer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUM_Hours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_PrivateTraining)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel_Customer
            // 
            this.Panel_Customer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(59)))), ((int)(((byte)(102)))));
            this.Panel_Customer.Controls.Add(this.NUM_Hours);
            this.Panel_Customer.Controls.Add(this.CB_Month);
            this.Panel_Customer.Controls.Add(this.CB_Coach);
            this.Panel_Customer.Controls.Add(this.CB_Athlete);
            this.Panel_Customer.Controls.Add(this.DGV_PrivateTraining);
            this.Panel_Customer.Controls.Add(this.label5);
            this.Panel_Customer.Controls.Add(this.label4);
            this.Panel_Customer.Controls.Add(this.label3);
            this.Panel_Customer.Controls.Add(this.label1);
            this.Panel_Customer.Controls.Add(this.Btn_Update);
            this.Panel_Customer.Controls.Add(this.BTN_Clear);
            this.Panel_Customer.Controls.Add(this.Btn_Delete);
            this.Panel_Customer.Controls.Add(this.Btn_Insert);
            this.Panel_Customer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_Customer.Location = new System.Drawing.Point(0, 0);
            this.Panel_Customer.Name = "Panel_Customer";
            this.Panel_Customer.Size = new System.Drawing.Size(1035, 632);
            this.Panel_Customer.TabIndex = 11;
            // 
            // NUM_Hours
            // 
            this.NUM_Hours.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.NUM_Hours.Location = new System.Drawing.Point(251, 130);
            this.NUM_Hours.Name = "NUM_Hours";
            this.NUM_Hours.Size = new System.Drawing.Size(243, 30);
            this.NUM_Hours.TabIndex = 42;
            this.NUM_Hours.ValueChanged += new System.EventHandler(this.NUM_Hours_ValueChanged);
            // 
            // CB_Month
            // 
            this.CB_Month.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_Month.FormattingEnabled = true;
            this.CB_Month.Location = new System.Drawing.Point(251, 184);
            this.CB_Month.Name = "CB_Month";
            this.CB_Month.Size = new System.Drawing.Size(243, 31);
            this.CB_Month.TabIndex = 39;
            this.CB_Month.SelectedIndexChanged += new System.EventHandler(this.CB_Month_SelectedIndexChanged);
            // 
            // CB_Coach
            // 
            this.CB_Coach.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_Coach.FormattingEnabled = true;
            this.CB_Coach.Location = new System.Drawing.Point(251, 80);
            this.CB_Coach.Name = "CB_Coach";
            this.CB_Coach.Size = new System.Drawing.Size(243, 31);
            this.CB_Coach.TabIndex = 39;
            this.CB_Coach.SelectedIndexChanged += new System.EventHandler(this.CB_Coach_SelectedIndexChanged);
            // 
            // CB_Athlete
            // 
            this.CB_Athlete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.CB_Athlete.FormattingEnabled = true;
            this.CB_Athlete.Location = new System.Drawing.Point(251, 29);
            this.CB_Athlete.Name = "CB_Athlete";
            this.CB_Athlete.Size = new System.Drawing.Size(243, 31);
            this.CB_Athlete.TabIndex = 39;
            this.CB_Athlete.SelectedIndexChanged += new System.EventHandler(this.CB_Athlete_SelectedIndexChanged);
            // 
            // DGV_PrivateTraining
            // 
            this.DGV_PrivateTraining.AllowUserToAddRows = false;
            this.DGV_PrivateTraining.AllowUserToDeleteRows = false;
            this.DGV_PrivateTraining.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_PrivateTraining.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_PrivateTraining.Location = new System.Drawing.Point(54, 273);
            this.DGV_PrivateTraining.Name = "DGV_PrivateTraining";
            this.DGV_PrivateTraining.ReadOnly = true;
            this.DGV_PrivateTraining.RowHeadersWidth = 51;
            this.DGV_PrivateTraining.RowTemplate.Height = 24;
            this.DGV_PrivateTraining.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_PrivateTraining.Size = new System.Drawing.Size(926, 236);
            this.DGV_PrivateTraining.TabIndex = 29;
            this.DGV_PrivateTraining.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_PrivateTraining_CellClick);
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
            this.label5.Text = "Training Month";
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
            this.label4.Text = "Training Hours";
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
            this.label3.Text = "Coach Name";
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
            this.label1.Text = "Athlete Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // PrivateTraining
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.Panel_Customer);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "PrivateTraining";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Private Training";
            this.Load += new System.EventHandler(this.PrivateTraining_Load);
            this.Panel_Customer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NUM_Hours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_PrivateTraining)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Panel_Customer;
        private System.Windows.Forms.ComboBox CB_Month;
        private System.Windows.Forms.ComboBox CB_Coach;
        private System.Windows.Forms.ComboBox CB_Athlete;
        private System.Windows.Forms.DataGridView DGV_PrivateTraining;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Btn_Update;
        private System.Windows.Forms.Button BTN_Clear;
        private System.Windows.Forms.Button Btn_Delete;
        private System.Windows.Forms.Button Btn_Insert;
        private System.Windows.Forms.NumericUpDown NUM_Hours;
    }
}