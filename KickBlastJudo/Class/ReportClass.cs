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
    internal class ReportClass : CommonClass
    {
        public DataGridView dataGridView
        {
            get;
            set;
        }


        public void LoadReport()
        {
            string sql =

            "SELECT " +

            "AR.AthleteName, " +

            "TA.TrainingPlan, " +

            "ISNULL(PT.TotalAmount,0) AS PrivateTrainingCost, " +

            "ISNULL(CA.TotalCompetitionCost,0) AS CompetitionCost, " +

            "(ISNULL(PT.TotalAmount,0) + " +
            "ISNULL(CA.TotalCompetitionCost,0)) " +

            "AS TotalCost " +

            "FROM AthleteRegistration AR " +

            "LEFT JOIN TrainingAssignment TA " +

            "ON AR.AthleteID = TA.AthleteID " +

            "LEFT JOIN PrivateTraining PT " +

            "ON AR.AthleteID = PT.AthleteID " +

            "LEFT JOIN CompetitionAssignment CA " +

            "ON AR.AthleteID = CA.AthleteID";

            ShowingDataFromGridView(
                sql,
                dataGridView);
        }


        public int GetTotalAthletes()
        {
            int count = 0;

            try
            {
                connectionString.Open();

                string sql =
                    "SELECT COUNT(*) " +
                    "FROM AthleteRegistration";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return count;
        }

        public double GetPrivateTrainingIncome()
        {
            double total = 0;

            try
            {
                connectionString.Open();

                string sql =

                    "SELECT ISNULL(SUM(TotalAmount),0) " +

                    "FROM PrivateTraining";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                total =
                    Convert.ToDouble(
                        cmd.ExecuteScalar());
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return total;
        }

        public double GetCompetitionIncome()
        {
            double total = 0;

            try
            {
                connectionString.Open();

                string sql =

                    "SELECT ISNULL(SUM(TotalCompetitionCost),0) " +

                    "FROM CompetitionAssignment";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                total =
                    Convert.ToDouble(
                        cmd.ExecuteScalar());
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return total;
        }


        public double GetTotalIncome()
        {
            return
                GetPrivateTrainingIncome()
                +
                GetCompetitionIncome();
        }

        public void LoadAthletes(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT AthleteName " +
                    "FROM AthleteRegistration";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                SqlDataReader dr =
                    cmd.ExecuteReader();

                combo.Items.Clear();

                while (dr.Read())
                {
                    combo.Items.Add(
                        dr["AthleteName"].ToString());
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
        }

        public void LoadIndividualReport(string athleteName)
        {
            string sql =

            "SELECT " +

            "AR.AthleteName, " +

            "TA.TrainingPlan, " +

            "ISNULL(PT.TotalAmount,0) " +

            "AS PrivateTrainingCost, " +

            "ISNULL(CA.TotalCompetitionCost,0) " +

            "AS CompetitionCost, " +

            "(ISNULL(PT.TotalAmount,0) + " +

            "ISNULL(CA.TotalCompetitionCost,0)) " +

            "AS TotalCost " +

            "FROM AthleteRegistration AR " +

            "LEFT JOIN TrainingAssignment TA " +

            "ON AR.AthleteID = TA.AthleteID " +

            "LEFT JOIN PrivateTraining PT " +

            "ON AR.AthleteID = PT.AthleteID " +

            "LEFT JOIN CompetitionAssignment CA " +

            "ON AR.AthleteID = CA.AthleteID " +

            "WHERE AR.AthleteName = '" +
            athleteName + "'";

            ShowingDataFromGridView(sql,dataGridView);
        }
    }
}
