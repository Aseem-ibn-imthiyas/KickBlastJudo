using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KickBlastJudo.Class.CommonClass;

namespace KickBlastJudo.Class
{
    internal class CompetitionManagementClass : CommonClass
    {

        public int CompetitionID { get; set; }

        public string CompetitionName { get; set; }

        public int CoachID { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Location { get; set; }

        public DataGridView dataGridView { get; set; }



        public void LoadCoaches(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT * FROM CoachRegistration";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, connectionString);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                combo.DataSource = dt;

                combo.DisplayMember = "CoachName";

                combo.ValueMember = "CoachID";

                combo.SelectedIndex = -1;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }
        }

        public bool ValidateCompetition()
        {            

            if (EndDate < StartDate)
            {
                MessageBox.Show(
                    "End Date cannot be before Start Date.");

                return false;
            }
                        

            if (EndTime < StartTime)
            {
                MessageBox.Show(
                    "End Time cannot be before Start Time.");

                return false;
            }
                        

            if (Location == "")
            {
                MessageBox.Show(
                    "Location cannot be empty.");

                return false;
            }

            return true;
        }


        public void insert()
        {
            if (!ValidateCompetition())
            {
                return;
            }

            string sql =

            "INSERT INTO Competition " +

            "(CompetitionName,CoachID,StartDate,EndDate,StartTime,EndTime,Location,RegisteredDate) " +

            "VALUES " +

            "('" + CompetitionName + "','" +
            CoachID + "','" +
            StartDate.ToString("yyyy-MM-dd") + "','" +
            EndDate.ToString("yyyy-MM-dd") + "','" +
            StartTime.ToString("HH:mm:ss") + "','" +
            EndTime.ToString("HH:mm:ss") + "','" +
            Location + "','" +
            DateTime.Now.ToString("yyyy-MM-dd") + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }

        public void update()
        {
            if (!ValidateCompetition())
            {
                return;
            }

            string sql =

            "UPDATE Competition SET " +

            "CompetitionName = '" + CompetitionName + "', " +

            "CoachID = '" + CoachID + "', " +

            "StartDate = '" +
            StartDate.ToString("yyyy-MM-dd") + "', " +

            "EndDate = '" +
            EndDate.ToString("yyyy-MM-dd") + "', " +

            "StartTime = '" +
            StartTime.ToString("HH:mm:ss") + "', " +

            "EndTime = '" +
            EndTime.ToString("HH:mm:ss") + "', " +

            "Location = '" + Location + "' " +

            "WHERE CompetitionID = '" +
            CompetitionID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }

        public void delete()
        {
            string sql =

            "DELETE FROM Competition " +

            "WHERE CompetitionID = '" +
            CompetitionID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }

        public void View()
        {
            string sql =

            "SELECT " +

            "C.CompetitionID, " +

            "C.CompetitionName, " +

            "CR.CoachName, " +

            "C.StartDate, " +

            "C.EndDate, " +

            "C.StartTime, " +

            "C.EndTime, " +

            "C.Location, " +

            "C.RegisteredDate " +

            "FROM Competition C " +

            "INNER JOIN CoachRegistration CR " +

            "ON C.CoachID = CR.CoachID";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}
