namespace KickBlastJudo
{
    partial class CostCalculation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CostCalculation));
            this.label2 = new System.Windows.Forms.Label();
            this.Btn_Load = new System.Windows.Forms.Button();
            this.CB_Athlete = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.LBL_AthleteName = new System.Windows.Forms.Label();
            this.LBL_TrainingPlan = new System.Windows.Forms.Label();
            this.LBL_WeightCategory = new System.Windows.Forms.Label();
            this.LBL_CurrentWeight = new System.Windows.Forms.Label();
            this.LBL_TrainingCost = new System.Windows.Forms.Label();
            this.LBL_CompetitionCost = new System.Windows.Forms.Label();
            this.LBL_CoachingCost = new System.Windows.Forms.Label();
            this.LBL_TotalCost = new System.Windows.Forms.Label();
            this.LBL_WeightResult = new System.Windows.Forms.Label();
            this.Btn_Clear = new System.Windows.Forms.Button();
            this.Btn_ExportPDF = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(24, 33);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(258, 41);
            this.label2.TabIndex = 30;
            this.label2.Text = "Athlete Selection";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Btn_Load
            // 
            this.Btn_Load.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Load.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.Btn_Load.Location = new System.Drawing.Point(553, 43);
            this.Btn_Load.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Load.Name = "Btn_Load";
            this.Btn_Load.Size = new System.Drawing.Size(91, 27);
            this.Btn_Load.TabIndex = 29;
            this.Btn_Load.Text = "Load";
            this.Btn_Load.UseVisualStyleBackColor = false;
            this.Btn_Load.Click += new System.EventHandler(this.Btn_Load_Click);
            // 
            // CB_Athlete
            // 
            this.CB_Athlete.FormattingEnabled = true;
            this.CB_Athlete.Location = new System.Drawing.Point(285, 46);
            this.CB_Athlete.Name = "CB_Athlete";
            this.CB_Athlete.Size = new System.Drawing.Size(243, 27);
            this.CB_Athlete.TabIndex = 32;
            this.CB_Athlete.SelectedIndexChanged += new System.EventHandler(this.CB_Athlete_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label1.Location = new System.Drawing.Point(24, 146);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 41);
            this.label1.TabIndex = 30;
            this.label1.Text = "Athlete Details";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label3.Location = new System.Drawing.Point(529, 146);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(238, 41);
            this.label3.TabIndex = 30;
            this.label3.Text = "Cost Summary  ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label4.Location = new System.Drawing.Point(25, 217);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 33);
            this.label4.TabIndex = 30;
            this.label4.Text = "Name";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label5.Location = new System.Drawing.Point(25, 268);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 33);
            this.label5.TabIndex = 30;
            this.label5.Text = "Plan";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label6.Location = new System.Drawing.Point(25, 319);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 33);
            this.label6.TabIndex = 30;
            this.label6.Text = "Weight";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label7.Location = new System.Drawing.Point(25, 370);
            this.label7.Margin = new System.Windows.Forms.Padding(0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 33);
            this.label7.TabIndex = 30;
            this.label7.Text = "Category";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label8.Location = new System.Drawing.Point(530, 217);
            this.label8.Margin = new System.Windows.Forms.Padding(0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(216, 33);
            this.label8.TabIndex = 30;
            this.label8.Text = "Training Cost ";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label9.Location = new System.Drawing.Point(530, 268);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(225, 33);
            this.label9.TabIndex = 30;
            this.label9.Text = "Competition Cost ";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label10.Location = new System.Drawing.Point(530, 319);
            this.label10.Margin = new System.Windows.Forms.Padding(0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(216, 33);
            this.label10.TabIndex = 30;
            this.label10.Text = "Coaching Cost";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label11.Location = new System.Drawing.Point(530, 370);
            this.label11.Margin = new System.Windows.Forms.Padding(0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(216, 33);
            this.label11.TabIndex = 30;
            this.label11.Text = "Total Cost ";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.label12.Location = new System.Drawing.Point(24, 510);
            this.label12.Margin = new System.Windows.Forms.Padding(0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(393, 41);
            this.label12.TabIndex = 30;
            this.label12.Text = "Weight Comparison Result";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_AthleteName
            // 
            this.LBL_AthleteName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_AthleteName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_AthleteName.Location = new System.Drawing.Point(209, 217);
            this.LBL_AthleteName.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_AthleteName.Name = "LBL_AthleteName";
            this.LBL_AthleteName.Size = new System.Drawing.Size(141, 33);
            this.LBL_AthleteName.TabIndex = 30;
            this.LBL_AthleteName.Text = ".";
            this.LBL_AthleteName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_TrainingPlan
            // 
            this.LBL_TrainingPlan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TrainingPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TrainingPlan.Location = new System.Drawing.Point(209, 268);
            this.LBL_TrainingPlan.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TrainingPlan.Name = "LBL_TrainingPlan";
            this.LBL_TrainingPlan.Size = new System.Drawing.Size(141, 33);
            this.LBL_TrainingPlan.TabIndex = 30;
            this.LBL_TrainingPlan.Text = ".";
            this.LBL_TrainingPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_WeightCategory
            // 
            this.LBL_WeightCategory.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_WeightCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_WeightCategory.Location = new System.Drawing.Point(209, 319);
            this.LBL_WeightCategory.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_WeightCategory.Name = "LBL_WeightCategory";
            this.LBL_WeightCategory.Size = new System.Drawing.Size(141, 33);
            this.LBL_WeightCategory.TabIndex = 30;
            this.LBL_WeightCategory.Text = ".";
            this.LBL_WeightCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_CurrentWeight
            // 
            this.LBL_CurrentWeight.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_CurrentWeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_CurrentWeight.Location = new System.Drawing.Point(209, 370);
            this.LBL_CurrentWeight.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_CurrentWeight.Name = "LBL_CurrentWeight";
            this.LBL_CurrentWeight.Size = new System.Drawing.Size(141, 33);
            this.LBL_CurrentWeight.TabIndex = 30;
            this.LBL_CurrentWeight.Text = ".";
            this.LBL_CurrentWeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_TrainingCost
            // 
            this.LBL_TrainingCost.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TrainingCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TrainingCost.Location = new System.Drawing.Point(773, 217);
            this.LBL_TrainingCost.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TrainingCost.Name = "LBL_TrainingCost";
            this.LBL_TrainingCost.Size = new System.Drawing.Size(216, 33);
            this.LBL_TrainingCost.TabIndex = 30;
            this.LBL_TrainingCost.Text = ".";
            this.LBL_TrainingCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_CompetitionCost
            // 
            this.LBL_CompetitionCost.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_CompetitionCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_CompetitionCost.Location = new System.Drawing.Point(773, 268);
            this.LBL_CompetitionCost.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_CompetitionCost.Name = "LBL_CompetitionCost";
            this.LBL_CompetitionCost.Size = new System.Drawing.Size(225, 33);
            this.LBL_CompetitionCost.TabIndex = 30;
            this.LBL_CompetitionCost.Text = ".";
            this.LBL_CompetitionCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_CoachingCost
            // 
            this.LBL_CoachingCost.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_CoachingCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_CoachingCost.Location = new System.Drawing.Point(773, 319);
            this.LBL_CoachingCost.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_CoachingCost.Name = "LBL_CoachingCost";
            this.LBL_CoachingCost.Size = new System.Drawing.Size(216, 33);
            this.LBL_CoachingCost.TabIndex = 30;
            this.LBL_CoachingCost.Text = ".";
            this.LBL_CoachingCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_TotalCost
            // 
            this.LBL_TotalCost.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_TotalCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_TotalCost.Location = new System.Drawing.Point(773, 370);
            this.LBL_TotalCost.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_TotalCost.Name = "LBL_TotalCost";
            this.LBL_TotalCost.Size = new System.Drawing.Size(216, 33);
            this.LBL_TotalCost.TabIndex = 30;
            this.LBL_TotalCost.Text = ".";
            this.LBL_TotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LBL_WeightResult
            // 
            this.LBL_WeightResult.AutoSize = true;
            this.LBL_WeightResult.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LBL_WeightResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(148)))), ((int)(((byte)(177)))));
            this.LBL_WeightResult.Location = new System.Drawing.Point(428, 512);
            this.LBL_WeightResult.Margin = new System.Windows.Forms.Padding(0);
            this.LBL_WeightResult.Name = "LBL_WeightResult";
            this.LBL_WeightResult.Size = new System.Drawing.Size(22, 35);
            this.LBL_WeightResult.TabIndex = 30;
            this.LBL_WeightResult.Text = ".";
            this.LBL_WeightResult.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Btn_Clear
            // 
            this.Btn_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_Clear.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.Btn_Clear.Location = new System.Drawing.Point(830, 43);
            this.Btn_Clear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_Clear.Name = "Btn_Clear";
            this.Btn_Clear.Size = new System.Drawing.Size(91, 27);
            this.Btn_Clear.TabIndex = 29;
            this.Btn_Clear.Text = "Clear";
            this.Btn_Clear.UseVisualStyleBackColor = false;
            this.Btn_Clear.Click += new System.EventHandler(this.Btn_Clear_Click);
            // 
            // Btn_ExportPDF
            // 
            this.Btn_ExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.Btn_ExportPDF.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.Btn_ExportPDF.Location = new System.Drawing.Point(927, 43);
            this.Btn_ExportPDF.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Btn_ExportPDF.Name = "Btn_ExportPDF";
            this.Btn_ExportPDF.Size = new System.Drawing.Size(91, 27);
            this.Btn_ExportPDF.TabIndex = 29;
            this.Btn_ExportPDF.Text = "Export";
            this.Btn_ExportPDF.UseVisualStyleBackColor = false;
            this.Btn_ExportPDF.Click += new System.EventHandler(this.Btn_ExportPDF_Click);
            // 
            // CostCalculation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1035, 632);
            this.Controls.Add(this.CB_Athlete);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LBL_TotalCost);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.LBL_CoachingCost);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.LBL_CurrentWeight);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.LBL_CompetitionCost);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.LBL_WeightCategory);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LBL_WeightResult);
            this.Controls.Add(this.LBL_TrainingCost);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.LBL_TrainingPlan);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.LBL_AthleteName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Btn_Clear);
            this.Controls.Add(this.Btn_ExportPDF);
            this.Controls.Add(this.Btn_Load);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CostCalculation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CostCalculation";
            this.Load += new System.EventHandler(this.CostCalculation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Btn_Load;
        private System.Windows.Forms.ComboBox CB_Athlete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label LBL_AthleteName;
        private System.Windows.Forms.Label LBL_TrainingPlan;
        private System.Windows.Forms.Label LBL_WeightCategory;
        private System.Windows.Forms.Label LBL_CurrentWeight;
        private System.Windows.Forms.Label LBL_TrainingCost;
        private System.Windows.Forms.Label LBL_CompetitionCost;
        private System.Windows.Forms.Label LBL_CoachingCost;
        private System.Windows.Forms.Label LBL_TotalCost;
        private System.Windows.Forms.Label LBL_WeightResult;
        private System.Windows.Forms.Button Btn_Clear;
        private System.Windows.Forms.Button Btn_ExportPDF;
    }
}