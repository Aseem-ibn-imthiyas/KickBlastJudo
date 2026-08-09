using KickBlastJudo.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo
{

    public partial class AthleteRegistration : Form
    {
        AthleteManagementClass AMC = new AthleteManagementClass();

        public AthleteRegistration()
        {
            InitializeComponent();
        }


        private void TB_AthleteName_TextChanged(object sender, EventArgs e)
        {
            AMC.AthleteName = TB_AthleteName.Text;
        }


        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            AMC.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            AMC.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            AMC.delete();
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {

            TB_AthleteName.Clear();

            TB_Email.Clear();

            TB_Phone.Clear();

            TB_NIC.Clear();

            TB_Age.Clear();

            CB_Gender.SelectedIndex = -1;

            RTB_Address.Clear();

            DTP_DOB.Value = DateTime.Now;
        }

        private void DGV_Athelete_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;

            if (rowIndex >= 0)
            {

                AMC.AthleteID =
                    Convert.ToInt32(
                        DGV_Athelete.Rows[rowIndex]
                        .Cells["AthleteID"].Value);

                TB_AthleteName.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["AthleteName"].Value.ToString();

                TB_Email.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["Email"].Value.ToString();

                TB_Phone.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["Phone"].Value.ToString();

                TB_NIC.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["NIC"].Value.ToString();

                DTP_DOB.Value =
                    Convert.ToDateTime(
                        DGV_Athelete.Rows[rowIndex]
                        .Cells["DOB"].Value);

                TB_Age.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["Age"].Value.ToString();

                CB_Gender.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["Gender"].Value.ToString();

                RTB_Address.Text =
                    DGV_Athelete.Rows[rowIndex]
                    .Cells["Address"].Value.ToString();
            }
        }

        private void AthleteManagement_Load_1(object sender, EventArgs e)
        {
            AMC.dataGridView = DGV_Athelete;

            AMC.View();

            CB_Gender.Items.Add("Male");
            CB_Gender.Items.Add("Female");

            AMC.CustomizeDataGridView(DGV_Athelete);
        }



        private void TB_Email_TextChanged(object sender, EventArgs e)
        {
            AMC.Email = TB_Email.Text;
        }

        private void TB_Phone_TextChanged(object sender, EventArgs e)
        {
            AMC.Phone = TB_Phone.Text;
        }

        private void TB_NIC_TextChanged(object sender, EventArgs e)
        {
            AMC.NIC = TB_NIC.Text;
        }

        private void DTP_DOB_ValueChanged(object sender, EventArgs e)
        {         

            AMC.DOB = DTP_DOB.Value;
            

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
                AMC.Age =
                    Convert.ToInt32(TB_Age.Text);
            }
        }

        private void CB_Gender_SelectedIndexChanged(object sender, EventArgs e)
        {
            AMC.Gender = CB_Gender.Text;
        }

        private void RTB_Address_TextChanged(object sender, EventArgs e)
        {
            AMC.Address = RTB_Address.Text;
        }
    }
}
