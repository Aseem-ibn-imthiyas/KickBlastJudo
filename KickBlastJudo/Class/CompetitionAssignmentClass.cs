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
    internal class CompetitionAssignmentClass : CommonClass
    {
        public int CompetitionAssignmentID { get; set; }

        public int AthleteID { get; set; }

        public int CompetitionID { get; set; }

        public string TrainingPlan { get; set; }

        public int NumberOfCompetitions { get; set; }

        public double CompetitionFee { get; set; } = 220.00;

        public double TotalCompetitionCost { get; set; }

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

                DataTable dt =
                    new DataTable();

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

        public void LoadCompetitions(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT * FROM Competition";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, connectionString);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                combo.DataSource = dt;

                combo.DisplayMember =
                    "CompetitionName";

                combo.ValueMember =
                    "CompetitionID";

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

        public string GetTrainingPlan(int athleteID)
        {
            string plan = "";

            try
            {
                connectionString.Open();

                string sql =

                    "SELECT TOP 1 TrainingPlan " +

                    "FROM TrainingAssignment " +

                    "WHERE AthleteID = '" +
                    athleteID + "'";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                object result =
                    cmd.ExecuteScalar();

                if (result != null)
                {
                    plan = result.ToString();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return plan;
        }

        public void CalculateTotal()
        {
            TotalCompetitionCost =
                NumberOfCompetitions *
                CompetitionFee;
        }


        public bool ValidateCompetition()
        {

            if (TrainingPlan == "Beginner")
            {
                MessageBox.Show(

                    "Beginner athletes cannot enter competitions.");

                return false;
            }


            if (NumberOfCompetitions < 0)
            {
                MessageBox.Show(

                    "Competition count cannot be negative.");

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

            CalculateTotal();

            string sql =

            "INSERT INTO CompetitionAssignment " +

            "(AthleteID,CompetitionID,NumberOfCompetitions,CompetitionFee,TotalCompetitionCost,RegisteredDate) " +

            "VALUES " +

            "('" + AthleteID + "','" +
            CompetitionID + "','" +
            NumberOfCompetitions + "','" +
            CompetitionFee + "','" +
            TotalCompetitionCost + "','" +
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

            CalculateTotal();

            string sql =

            "UPDATE CompetitionAssignment SET " +

            "AthleteID = '" + AthleteID + "', " +

            "CompetitionID = '" + CompetitionID + "', " +

            "NumberOfCompetitions = '" +
            NumberOfCompetitions + "', " +

            "CompetitionFee = '" +
            CompetitionFee + "', " +

            "TotalCompetitionCost = '" +
            TotalCompetitionCost + "' " +

            "WHERE CompetitionAssignmentID = '" +
            CompetitionAssignmentID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }

        public void delete()
        {
            string sql =

            "DELETE FROM CompetitionAssignment " +

            "WHERE CompetitionAssignmentID = '" +
            CompetitionAssignmentID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }

        public void View()
        {
            string sql =

            "SELECT " +

            "CA.CompetitionAssignmentID, " +

            "AR.AthleteName, " +

            "C.CompetitionName, " +

            "TA.TrainingPlan, " +

            "CA.NumberOfCompetitions, " +

            "CA.CompetitionFee, " +

            "CA.TotalCompetitionCost, " +

            "CA.RegisteredDate " +

            "FROM CompetitionAssignment CA " +

            "INNER JOIN AthleteRegistration AR " +

            "ON CA.AthleteID = AR.AthleteID " +

            "INNER JOIN Competition C " +

            "ON CA.CompetitionID = C.CompetitionID " +

            "INNER JOIN TrainingAssignment TA " +

            "ON AR.AthleteID = TA.AthleteID";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}
