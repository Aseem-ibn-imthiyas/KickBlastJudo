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
    public partial class TrainingAssignment : Form
    {
        TrainingAssignmentClass TAC = new TrainingAssignmentClass();
        public TrainingAssignment()
        {
            InitializeComponent();
        }

        private void TrainingAssignment_Load(object sender, EventArgs e)
        {

            TAC.dataGridView = DGV_Training;

            TAC.View();


            TAC.LoadAthletes(CB_Athlete);

            TAC.LoadCoaches(CB_Coach);


            CB_Athlete.SelectedIndex = -1;

            CB_Coach.SelectedIndex = -1;


            CB_TrainingPlan.Items.Add("Beginner");

            CB_TrainingPlan.Items.Add("Intermediate");

            CB_TrainingPlan.Items.Add("Elite");


            TAC.CustomizeDataGridView(DGV_Training);
        }

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Athlete.SelectedValue != null && CB_Athlete.SelectedValue is int)
            {
                TAC.AthleteID =
                    Convert.ToInt32(
                        CB_Athlete.SelectedValue);
            }
        }

        private void CB_Coach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Coach.SelectedValue != null && CB_Coach.SelectedValue is int)
            {
                TAC.CoachID =
                    Convert.ToInt32(
                        CB_Coach.SelectedValue);
            }
        }

        private void CB_TrainingPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            TAC.TrainingPlan =
                CB_TrainingPlan.Text;
        }


        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            TAC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            TAC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            TAC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            CB_Athlete.SelectedIndex = -1;

            CB_Coach.SelectedIndex = -1;

            CB_TrainingPlan.SelectedIndex = -1;

            TB_CurrentWeight.Clear();

        }

        private void TB_CurrentWeight_TextChanged(object sender, EventArgs e)
        {
            double weight = 0;

            if (double.TryParse(
                TB_CurrentWeight.Text,
                out weight))
            {
                TAC.CurrentWeight = weight;

                TAC.GenerateWeightCategory();


            }
        }

        private void DGV_Training_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {
                TAC.TrainingID =
                    Convert.ToInt32(
                        DGV_Training.Rows[rowIndex]
                        .Cells["TrainingID"].Value);

                CB_Athlete.Text =
                    DGV_Training.Rows[rowIndex]
                    .Cells["AthleteName"].Value.ToString();

                CB_Coach.Text =
                    DGV_Training.Rows[rowIndex]
                    .Cells["CoachName"].Value.ToString();

                CB_TrainingPlan.Text =
                    DGV_Training.Rows[rowIndex]
                    .Cells["TrainingPlan"].Value.ToString();

                TB_CurrentWeight.Text =
                    DGV_Training.Rows[rowIndex]
                    .Cells["CurrentWeight"].Value.ToString();

            }
        }
    }
}
