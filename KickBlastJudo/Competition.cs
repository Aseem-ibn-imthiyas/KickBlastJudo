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
    public partial class Competition : Form
    {
        CompetitionManagementClass CMC = new CompetitionManagementClass();
        public Competition()
        {
            InitializeComponent();
        }

        private void TB_CompetitionName_TextChanged(object sender, EventArgs e)
        {
            CMC.CompetitionName =
                TB_CompetitionName.Text;
        }

        private void CB_HostingCoach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_HostingCoach.SelectedValue is int)
            {
                CMC.CoachID =
                    (int)CB_HostingCoach.SelectedValue;
            }
        }

        private void DTP_StartDate_ValueChanged(object sender, EventArgs e)
        {
            CMC.StartDate =
                DTP_StartDate.Value;
        }

        private void DTP_EndDate_ValueChanged(object sender, EventArgs e)
        {
            CMC.EndDate =
                DTP_EndDate.Value;
        }

        private void DTP_StartTime_ValueChanged(object sender, EventArgs e)
        {
            CMC.StartTime =
                DTP_StartTime.Value;
        }

        private void DTP_EndTime_ValueChanged(object sender, EventArgs e)
        {
            CMC.EndTime =
                DTP_EndTime.Value;
        }

        private void TB_Location_TextChanged(object sender, EventArgs e)
        {
            CMC.Location =
                TB_Location.Text;
        }

        private void DGV_Competition_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {
                CMC.CompetitionID =
                    Convert.ToInt32(
                        DGV_Competition.Rows[rowIndex]
                        .Cells["CompetitionID"].Value);

                TB_CompetitionName.Text =
                    DGV_Competition.Rows[rowIndex]
                    .Cells["CompetitionName"].Value.ToString();

                CB_HostingCoach.Text =
                    DGV_Competition.Rows[rowIndex]
                    .Cells["CoachName"].Value.ToString();

                DTP_StartDate.Value =
                    Convert.ToDateTime(
                        DGV_Competition.Rows[rowIndex]
                        .Cells["StartDate"].Value);

                DTP_EndDate.Value =
                    Convert.ToDateTime(
                        DGV_Competition.Rows[rowIndex]
                        .Cells["EndDate"].Value);

                DTP_StartTime.Value =
                    DateTime.Parse(
                        DGV_Competition.Rows[rowIndex]
                        .Cells["StartTime"].Value.ToString());

                DTP_EndTime.Value =
                    DateTime.Parse(
                        DGV_Competition.Rows[rowIndex]
                        .Cells["EndTime"].Value.ToString());

                TB_Location.Text =
                    DGV_Competition.Rows[rowIndex]
                    .Cells["Location"].Value.ToString();
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            CMC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            CMC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            CMC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            TB_CompetitionName.Clear();

            CB_HostingCoach.SelectedIndex = -1;

            TB_Location.Clear();

            DTP_StartDate.Value =
                DateTime.Now;

            DTP_EndDate.Value =
                DateTime.Now;

            DTP_StartTime.Value =
                DateTime.Now;

            DTP_EndTime.Value =
                DateTime.Now;
        }

        private void Competition_Load(object sender, EventArgs e)
        {

            CMC.dataGridView =
                DGV_Competition;

            CMC.View();

            CMC.LoadCoaches(
                CB_HostingCoach);


            CB_HostingCoach.SelectedIndex = -1;


            DTP_StartTime.Format =
                DateTimePickerFormat.Time;

            DTP_StartTime.ShowUpDown = true;

            DTP_EndTime.Format =
                DateTimePickerFormat.Time;

            DTP_EndTime.ShowUpDown = true;


            CMC.CustomizeDataGridView(
                DGV_Competition);
        }
    }
}
