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
    public partial class CoachRegistration : Form
    {
        CoachRegistrationClass CRC =  new CoachRegistrationClass();
        public CoachRegistration()
        {
            InitializeComponent();
        }

        private void CoachRegistration_Load(object sender, EventArgs e)
        {
            CRC.dataGridView = DGV_Coach;

            CRC.View();

            CB_Specialization.Items.Add("Beginner Coach");

            CB_Specialization.Items.Add("Intermediate Coach");

            CB_Specialization.Items.Add("Elite Coach");

            CB_Specialization.Items.Add("Fitness Coach");

            CB_Specialization.Items.Add("Competition Coach");


            CB_Gender.Items.Add("Male");

            CB_Gender.Items.Add("Female");


            CRC.CustomizeDataGridView(DGV_Coach);
        }

        private void TB_CoachName_TextChanged(object sender, EventArgs e)
        {
            CRC.CoachName = TB_CoachName.Text;
        }

        private void TB_Email_TextChanged(object sender, EventArgs e)
        {
            CRC.Email = TB_Email.Text;
        }

        private void TB_Phone_TextChanged(object sender, EventArgs e)
        {
            CRC.Phone = TB_Phone.Text;
        }

        private void TB_NIC_TextChanged(object sender, EventArgs e)
        {
            CRC.NIC = TB_NIC.Text;
        }

        private void DTP_DOB_ValueChanged(object sender, EventArgs e)
        {
            CRC.DOB = DTP_DOB.Value;

            int age =
                DateTime.Now.Year -
                DTP_DOB.Value.Year;

            if (DateTime.Now.DayOfYear <
                DTP_DOB.Value.DayOfYear)
            {
                age--;
            }

            TB_Age.Text = age.ToString();
        }

        private void TB_Age_TextChanged(object sender, EventArgs e)
        {
            if (TB_Age.Text != "")
            {
                CRC.Age =
                    Convert.ToInt32(TB_Age.Text);
            }
        }

        private void CB_Gender_SelectedIndexChanged(object sender, EventArgs e)
        {
            CRC.Gender = CB_Gender.Text;
        }

        private void RTB_Address_TextChanged(object sender, EventArgs e)
        {
            CRC.Address = RTB_Address.Text;
        }

        private void CB_Specialization_SelectedIndexChanged(object sender, EventArgs e)
        {
            CRC.Specialization = CB_Specialization.Text;
        }

        private void NUM_Experience_ValueChanged(object sender, EventArgs e)
        {
            CRC.ExperienceYears = Convert.ToInt32(NUM_Experience.Value);
        }

        private void TB_Salary_TextChanged(object sender, EventArgs e)
        {
            if (TB_Salary.Text != "")
            {
                CRC.Salary =
                    Convert.ToDouble(TB_Salary.Text);
            }
        }

        private void DGV_Coach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {
                CRC.CoachID =
                    Convert.ToInt32(
                        DGV_Coach.Rows[rowIndex]
                        .Cells["CoachID"].Value);

                TB_CoachName.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["CoachName"].Value.ToString();

                TB_Email.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Email"].Value.ToString();

                TB_Phone.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Phone"].Value.ToString();

                TB_NIC.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["NIC"].Value.ToString();

                object dobValue =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["DOB"].Value;

                if (dobValue != DBNull.Value)
                {
                    DTP_DOB.Value =
                        Convert.ToDateTime(dobValue);
                }

                TB_Age.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Age"].Value.ToString();

                CB_Gender.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Gender"].Value.ToString();

                RTB_Address.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Address"].Value.ToString();

                CB_Specialization.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Specialization"].Value.ToString();

                NUM_Experience.Value =
                    Convert.ToDecimal(
                        DGV_Coach.Rows[rowIndex]
                        .Cells["ExperienceYears"].Value);

                TB_Salary.Text =
                    DGV_Coach.Rows[rowIndex]
                    .Cells["Salary"].Value.ToString();
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            CRC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            CRC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            CRC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            TB_CoachName.Clear();

            TB_Email.Clear();

            TB_Phone.Clear();

            TB_NIC.Clear();

            TB_Age.Clear();

            TB_Salary.Clear();

            CB_Gender.SelectedIndex = -1;

            CB_Specialization.SelectedIndex = -1;

            RTB_Address.Clear();

            NUM_Experience.Value = 0;

            DTP_DOB.Value = DateTime.Now;
        }
    }
}
