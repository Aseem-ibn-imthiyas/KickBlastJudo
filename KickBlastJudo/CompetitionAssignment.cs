using KickBlastJudo.Class;
using Org.BouncyCastle.Crypto.Macs;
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
    public partial class CompetitionAssignment : Form
    {
        CompetitionAssignmentClass CAC = new CompetitionAssignmentClass();

        public CompetitionAssignment()
        {
            InitializeComponent();
        }

        private void DGV_CompetitionAssignment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {
                CAC.CompetitionAssignmentID =
                    Convert.ToInt32(
                        DGV_CompetitionAssignment
                        .Rows[rowIndex]
                        .Cells["CompetitionAssignmentID"]
                        .Value);

                CB_Athlete.Text =
                    DGV_CompetitionAssignment
                    .Rows[rowIndex]
                    .Cells["AthleteName"]
                    .Value.ToString();

                CB_Competition.Text =
                    DGV_CompetitionAssignment
                    .Rows[rowIndex]
                    .Cells["CompetitionName"]
                    .Value.ToString();

                LBL_TrainingPlan.Text =
                    DGV_CompetitionAssignment
                    .Rows[rowIndex]
                    .Cells["TrainingPlan"]
                    .Value.ToString();

                NUM_Competitions.Value =
                    Convert.ToDecimal(
                        DGV_CompetitionAssignment
                        .Rows[rowIndex]
                        .Cells["NumberOfCompetitions"]
                        .Value);

                LBL_TotalCost.Text =
                    "Rs. " +
                    DGV_CompetitionAssignment
                    .Rows[rowIndex]
                    .Cells["TotalCompetitionCost"]
                    .Value.ToString();
            }
        }

        private void CompetitionAssignment_Load(object sender, EventArgs e)
        {        

            CAC.dataGridView = DGV_CompetitionAssignment;

            CAC.View();

            CAC.LoadAthletes(CB_Athlete);

            CAC.LoadCompetitions(CB_Competition);

            CB_Athlete.SelectedIndex = -1;

            CB_Competition.SelectedIndex = -1;

            LBL_CompetitionFee.Text = "Rs. 220.00";

            LBL_TotalCost.Text = "Rs. 0.00";

            CAC.CustomizeDataGridView(DGV_CompetitionAssignment);
        }
        

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Athlete.SelectedValue is int)
            {
                CAC.AthleteID =
                    (int)CB_Athlete.SelectedValue;

                CAC.TrainingPlan =
                    CAC.GetTrainingPlan(
                        CAC.AthleteID);

                LBL_TrainingPlan.Text =
                    CAC.TrainingPlan;
            }
        }

        private void CB_Competition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Competition.SelectedValue is int)
            {
                CAC.CompetitionID =
                    (int)CB_Competition.SelectedValue;
            }
        }

        private void LBL_TrainingPlan_Click(object sender, EventArgs e)
        {

        }

        private void NUM_Competitions_ValueChanged(object sender, EventArgs e)
        {
            CAC.NumberOfCompetitions =
                Convert.ToInt32(
                    NUM_Competitions.Value);

            CAC.CalculateTotal();

            LBL_TotalCost.Text =
                "Rs. " +
                CAC.TotalCompetitionCost
                .ToString("0.00");
        }

        private void LBL_CompetitionFee_Click(object sender, EventArgs e)
        {

        }

        private void LBL_TotalCost_Click(object sender, EventArgs e)
        {

        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            CAC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            CAC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            CAC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            CB_Athlete.SelectedIndex = -1;

            CB_Competition.SelectedIndex = -1;

            NUM_Competitions.Value = 0;

            LBL_TrainingPlan.Text = "";

            LBL_TotalCost.Text =
                "Rs. 0.00";
        }
    }
}
