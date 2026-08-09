using KickBlastJudo.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class PrivateTraining : Form
    {
        PrivateTrainingClass PTC = new PrivateTrainingClass();
        public PrivateTraining()
        {
            InitializeComponent();
        }

        private void PrivateTraining_Load(object sender, EventArgs e)
        {

            PTC.dataGridView =
                DGV_PrivateTraining;

            PTC.View();

            PTC.LoadAthletes(CB_Athlete);

            PTC.LoadCoaches(CB_Coach);

            CB_Month.Items.Add("January");
            CB_Month.Items.Add("February");
            CB_Month.Items.Add("March");
            CB_Month.Items.Add("April");
            CB_Month.Items.Add("May");
            CB_Month.Items.Add("June");
            CB_Month.Items.Add("July");
            CB_Month.Items.Add("August");
            CB_Month.Items.Add("September");
            CB_Month.Items.Add("October");
            CB_Month.Items.Add("November");
            CB_Month.Items.Add("December");

            NUM_Hours.Maximum = 20;


            PTC.CustomizeDataGridView(
                DGV_PrivateTraining);

            CB_Athlete.SelectedIndex = -1;

            CB_Coach.SelectedIndex = -1;
        }

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Athlete.SelectedValue is int)
            {
                PTC.AthleteID =
                    (int)CB_Athlete.SelectedValue;
            }
        }

        private void CB_Coach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Coach.SelectedValue is int)
            {
                PTC.CoachID =
                    (int)CB_Coach.SelectedValue;
            }
        }

        private void NUM_Hours_ValueChanged(object sender, EventArgs e)
        {
            PTC.TrainingHours =
                Convert.ToInt32(NUM_Hours.Value);

            PTC.CalculateTotal();
            
        }

        private void CB_Month_SelectedIndexChanged(object sender, EventArgs e)
        {
            PTC.TrainingMonth =
                CB_Month.Text;
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            PTC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            PTC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            PTC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            CB_Athlete.SelectedIndex = -1;

            CB_Coach.SelectedIndex = -1;

            CB_Month.SelectedIndex = -1;

            NUM_Hours.Value = 0;
            
        }

        private void DGV_PrivateTraining_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {
                PTC.PrivateTrainingID =
                    Convert.ToInt32(
                        DGV_PrivateTraining
                        .Rows[rowIndex]
                        .Cells["PrivateTrainingID"]
                        .Value);

                CB_Athlete.Text =
                    DGV_PrivateTraining
                    .Rows[rowIndex]
                    .Cells["AthleteName"]
                    .Value.ToString();

                CB_Coach.Text =
                    DGV_PrivateTraining
                    .Rows[rowIndex]
                    .Cells["CoachName"]
                    .Value.ToString();

                NUM_Hours.Value =
                    Convert.ToDecimal(
                        DGV_PrivateTraining
                        .Rows[rowIndex]
                        .Cells["TrainingHours"]
                        .Value);

                CB_Month.Text =
                    DGV_PrivateTraining
                    .Rows[rowIndex]
                    .Cells["TrainingMonth"]
                    .Value.ToString();

               
            }
        }
    }
}
