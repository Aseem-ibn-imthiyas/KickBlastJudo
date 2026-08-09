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
    internal class PrivateTrainingClass : CommonClass
    {

        public int PrivateTrainingID { get; set; }

        public int AthleteID { get; set; }

        public int CoachID { get; set; }

        public int TrainingHours { get; set; }

        public double HourlyRate { get; set; } = 90.50;

        public double TotalAmount { get; set; }

        public string TrainingMonth { get; set; }

        public DataGridView dataGridView { get; set; }

        public void LoadAthletes(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT * FROM AthleteRegistration";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, connectionString);

                DataTable dt = new DataTable();

                da.Fill(dt);

                combo.DataSource = dt;

                combo.DisplayMember = "AthleteName";

                combo.ValueMember = "AthleteID";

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

        public void LoadCoaches(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT * FROM CoachRegistration";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, connectionString);

                DataTable dt = new DataTable();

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

        public void CalculateTotal()
        {
            TotalAmount = TrainingHours * HourlyRate;
        }

        public bool ValidateHours()
        {
            if (TrainingHours < 0)
            {
                MessageBox.Show(
                    "Training hours cannot be negative.");

                return false;
            }

            if (TrainingHours > 20)
            {
                MessageBox.Show(
                    "Maximum training hours per month is 20.");

                return false;
            }

            return true;
        }

        public void insert()
        {
            if (!ValidateHours())
            {
                return;
            }

            CalculateTotal();

            string sql =

            "INSERT INTO PrivateTraining " +

            "(AthleteID,CoachID,TrainingHours,HourlyRate,TotalAmount,TrainingMonth,RegisteredDate) " +

            "VALUES " +

            "('" + AthleteID + "','" +
            CoachID + "','" +
            TrainingHours + "','" +
            HourlyRate + "','" +
            TotalAmount + "','" +
            TrainingMonth + "','" +
            DateTime.Now.ToString("yyyy-MM-dd") + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }

        public void update()
        {
            if (!ValidateHours())
            {
                return;
            }

            CalculateTotal();

            string sql =

            "UPDATE PrivateTraining SET " +

            "AthleteID = '" + AthleteID + "', " +

            "CoachID = '" + CoachID + "', " +

            "TrainingHours = '" + TrainingHours + "', " +

            "HourlyRate = '" + HourlyRate + "', " +

            "TotalAmount = '" + TotalAmount + "', " +

            "TrainingMonth = '" + TrainingMonth + "' " +

            "WHERE PrivateTrainingID = '" +
            PrivateTrainingID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }

        public void delete()
        {
            string sql =

            "DELETE FROM PrivateTraining " +

            "WHERE PrivateTrainingID = '" +
            PrivateTrainingID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }

        public void View()
        {
            string sql =

            "SELECT " +

            "PT.PrivateTrainingID, " +

            "AR.AthleteName, " +

            "CR.CoachName, " +

            "PT.TrainingHours, " +

            "PT.HourlyRate, " +

            "PT.TotalAmount, " +

            "PT.TrainingMonth, " +

            "PT.RegisteredDate " +

            "FROM PrivateTraining PT " +

            "INNER JOIN AthleteRegistration AR " +

            "ON PT.AthleteID = AR.AthleteID " +

            "INNER JOIN CoachRegistration CR " +

            "ON PT.CoachID = CR.CoachID";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}
