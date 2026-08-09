namespace KickBlastJudo
{
    partial class Payment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payment));
            this.CB_Athlete = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.LBL_TotalAmount = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.DTP_PaymentDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CB_PaymentMethod = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CB_PaymentStatus = new System.Windows.Forms.ComboBox();
            this.DGV_Payment = new System.Windows.Forms.DataGridView();
            this.Btn_Update = new System.Windows.Forms.Button();
            this.Btn_Clear = new System.Windows.Forms.Button();
            this.Btn_Delete = new System.Windows.Forms.Button();
            this.Btn_Save = new System.Windows.Forms.Button();
            this.Btn_ExportPDF = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Payment)).BeginInit();
            this.SuspendLayout();
            // 
            // CB_Athlete
            // 
            this.CB_Athlete.FormattingEnabled = true;
            this.CB_Athlete.Location = new System.Drawing.Point(256, 38);
            this.CB_Athlete.Name = "CB_Athlete";
            this.CB_Athlete.Size = new System.Drawing.Size(243, 27);
            this.CB_Athlete.TabIndex = 33;
            this.CB_Athlete.SelectedIndexChanged += new System.EventHandler(this.CB_Athlete_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label3.Location = new System.Drawing.Point(24, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(219, 33);
            this.label3.TabIndex = 32;
            this.label3.Text = "Select Athelete";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_TotalAmount
            // 
            this.LBL_TotalAmount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TotalAmount.Location = new System.Drawing.Point(250, 94);
            this.LBL_TotalAmount.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TotalAmount.Name = "LBL_TotalAmount";
            this.LBL_TotalAmount.Size = new System.Drawing.Size(249, 33);
            this.LBL_TotalAmount.TabIndex = 34;
            this.LBL_TotalAmount.Text = ".";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label4.Location = new System.Drawing.Point(24, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(184, 33);
            this.label4.TabIndex = 35;
            this.label4.Text = "Total Amount";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DTP_PaymentDate
            // 
            this.DTP_PaymentDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.DTP_PaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DTP_PaymentDate.Location = new System.Drawing.Point(256, 156);
            this.DTP_PaymentDate.Name = "DTP_PaymentDate";
            this.DTP_PaymentDate.Size = new System.Drawing.Size(243, 30);
            this.DTP_PaymentDate.TabIndex = 36;
            this.DTP_PaymentDate.Value = new System.DateTime(2026, 1, 16, 0, 0, 0, 0);
            this.DTP_PaymentDate.ValueChanged += new System.EventHandler(this.DTP_PaymentDate_ValueChanged);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label1.Location = new System.Drawing.Point(24, 151);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 33);
            this.label1.TabIndex = 35;
            this.label1.Text = "Payment Date";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(536, 35);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 33);
            this.label2.TabIndex = 32;
            this.label2.Text = "Payment Method";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CB_PaymentMethod
            // 
            this.CB_PaymentMethod.FormattingEnabled = true;
            this.CB_PaymentMethod.Location = new System.Drawing.Point(768, 41);
            this.CB_PaymentMethod.Name = "CB_PaymentMethod";
            this.CB_PaymentMethod.Size = new System.Drawing.Size(243, 27);
            this.CB_PaymentMethod.TabIndex = 33;
            this.CB_PaymentMethod.SelectedIndexChanged += new System.EventHandler(this.CB_PaymentMethod_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label5.Location = new System.Drawing.Point(536, 93);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(219, 33);
            this.label5.TabIndex = 32;
            this.label5.Text = "Payment Status";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CB_PaymentStatus
            // 
            this.CB_PaymentStatus.FormattingEnabled = true;
            this.CB_PaymentStatus.Location = new System.Drawing.Point(768, 97);
            this.CB_PaymentStatus.Name = "CB_PaymentStatus";
            this.CB_PaymentStatus.Size = new System.Drawing.Size(243, 27);
            this.CB_PaymentStatus.TabIndex = 33;
            this.CB_PaymentStatus.SelectedIndexChanged += new System.EventHandler(this.CB_PaymentStatus_SelectedIndexChanged);
            // 
            // DGV_Payment
            // 
            this.DGV_Payment.AllowUserToAddRows = false;
            this.DGV_Payment.AllowUserToDeleteRows = false;
            this.DGV_Payment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Payment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Payment.Location = new System.Drawing.Point(54, 262);
            this.DGV_Payment.Name = "DGV_Payment";
            this.DGV_Payment.ReadOnly = true;
            this.DGV_Payment.RowHeadersWidth = 51;
            this.DGV_Payment.RowTemplate.Height = 24;
            this.DGV_Payment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Payment.Size = new System.Drawing.Size(926, 216);
            this.DGV_Payment.TabIndex = 41;
            this.DGV_Payment.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Payment_CellClick);

            // 
            // Btn_Update
            // 
            this.Btn_Update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Update.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Update.Location = new System.Drawing.Point(244, 534);
            this.Btn_Update.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Update.Name = "Btn_Update";
            this.Btn_Update.Size = new System.Drawing.Size(117, 57);
            this.Btn_Update.TabIndex = 38;
            this.Btn_Update.Text = "Update";
            this.Btn_Update.UseVisualStyleBackColor = false;
            this.Btn_Update.Click += new System.EventHandler(this.Btn_Update_Click);
            // 
            // Btn_Clear
            // 
            this.Btn_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Clear.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Clear.Location = new System.Drawing.Point(588, 534);
            this.Btn_Clear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Clear.Name = "Btn_Clear";
            this.Btn_Clear.Size = new System.Drawing.Size(117, 57);
            this.Btn_Clear.TabIndex = 39;
            this.Btn_Clear.Text = "Clear";
            this.Btn_Clear.UseVisualStyleBackColor = false;
            this.Btn_Clear.Click += new System.EventHandler(this.Btn_Clear_Click);
            // 
            // Btn_Delete
            // 
            this.Btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Delete.Location = new System.Drawing.Point(416, 534);
            this.Btn_Delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Delete.Name = "Btn_Delete";
            this.Btn_Delete.Size = new System.Drawing.Size(117, 57);
            this.Btn_Delete.TabIndex = 40;
            this.Btn_Delete.Text = "Delete";
            this.Btn_Delete.UseVisualStyleBackColor = false;
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            // 
            // Btn_Save
            // 
            this.Btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Save.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_Save.Location = new System.Drawing.Point(72, 534);
            this.Btn_Save.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Save.Name = "Btn_Save";
            this.Btn_Save.Size = new System.Drawing.Size(117, 57);
            this.Btn_Save.TabIndex = 37;
            this.Btn_Save.Text = "Insert";
            this.Btn_Save.UseVisualStyleBackColor = false;
            this.Btn_Save.Click += new System.EventHandler(this.Btn_Save_Click);
            // 
            // Btn_ExportPDF
            // 
            this.Btn_ExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_ExportPDF.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.Btn_ExportPDF.Location = new System.Drawing.Point(849, 534);
            this.Btn_ExportPDF.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_ExportPDF.Name = "Btn_ExportPDF";
            this.Btn_ExportPDF.Size = new System.Drawing.Size(117, 57);
            this.Btn_ExportPDF.TabIndex = 39;
            this.Btn_ExportPDF.Text = "Export";
            this.Btn_ExportPDF.UseVisualStyleBackColor = false;
            this.Btn_ExportPDF.Click += new System.EventHandler(this.Btn_ExportPDF_Click);
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.DGV_Payment);
            this.Controls.Add(this.Btn_Update);
            this.Controls.Add(this.Btn_ExportPDF);
            this.Controls.Add(this.Btn_Clear);
            this.Controls.Add(this.Btn_Delete);
            this.Controls.Add(this.Btn_Save);
            this.Controls.Add(this.DTP_PaymentDate);
            this.Controls.Add(this.LBL_TotalAmount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.CB_PaymentStatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.CB_PaymentMethod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CB_Athlete);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.Payment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Payment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox CB_Athlete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LBL_TotalAmount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker DTP_PaymentDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CB_PaymentMethod;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CB_PaymentStatus;
        private System.Windows.Forms.DataGridView DGV_Payment;
        private System.Windows.Forms.Button Btn_Update;
        private System.Windows.Forms.Button Btn_Clear;
        private System.Windows.Forms.Button Btn_Delete;
        private System.Windows.Forms.Button Btn_Save;
        private System.Windows.Forms.Button Btn_ExportPDF;
    }
}