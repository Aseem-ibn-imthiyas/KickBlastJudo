using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KickBlastJudo.Class
{
    internal class CostCalculationClass : CommonClass
    {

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

        public DataTable GetCostDetails(
            string athleteName)
        {
            DataTable dt =
                new DataTable();

            try
            {
                connectionString.Open();

                string sql =

                "SELECT " +

                "AR.AthleteName, " +

                "TA.TrainingPlan, " +

                "TA.CurrentWeight, " +

                "TA.WeightCategory, " +

                "ISNULL(CA.TotalCompetitionCost,0) " +

                "AS CompetitionCost, " +

                "ISNULL(PT.TotalAmount,0) " +

                "AS CoachingCost, " +

 

                "CASE " +

                "WHEN TA.TrainingPlan='Beginner' " +
                "THEN 1000 " +

                "WHEN TA.TrainingPlan='Intermediate' " +
                "THEN 1200 " +

                "WHEN TA.TrainingPlan='Elite' " +
                "THEN 1400 " +

                "ELSE 0 END " +

                "AS TrainingCost, " +

 

                "(" +

                "ISNULL(CA.TotalCompetitionCost,0) + " +

                "ISNULL(PT.TotalAmount,0) + " +

                "CASE " +

                "WHEN TA.TrainingPlan='Beginner' " +
                "THEN 1000 " +

                "WHEN TA.TrainingPlan='Intermediate' " +
                "THEN 1200 " +

                "WHEN TA.TrainingPlan='Elite' " +
                "THEN 1400 " +

                "ELSE 0 END " +

                ") AS TotalCost " +

                "FROM AthleteRegistration AR " +

                "LEFT JOIN TrainingAssignment TA " +

                "ON AR.AthleteID = TA.AthleteID " +

                "LEFT JOIN CompetitionAssignment CA " +

                "ON AR.AthleteID = CA.AthleteID " +

                "LEFT JOIN PrivateTraining PT " +

                "ON AR.AthleteID = PT.AthleteID " +

                "WHERE AR.AthleteName = @name";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                cmd.Parameters.AddWithValue(
                    "@name",
                    athleteName);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return dt;
        }

        public string GetWeightMessage(
            double weight,
            string category)
        {
            double limit = 0;

            if (category == "Flyweight")
            {
                limit = 66;
            }

            else if (category == "Lightweight")
            {
                limit = 73;
            }

            else if (category == "Light-Middleweight")
            {
                limit = 81;
            }

            else if (category == "Middleweight")
            {
                limit = 90;
            }

            else if (category == "Light-Heavyweight")
            {
                limit = 100;
            }

            else
            {
                return "No Weight Limit";
            }

            if (weight > limit)
            {
                return "Above category by " +
                       (weight - limit)
                       .ToString("0.00") +
                       " kg";
            }

            else if (weight < limit)
            {
                return "Below category by " +
                       (limit - weight)
                       .ToString("0.00") +
                       " kg";
            }

            else
            {
                return "Perfect Weight";
            }
        }
    }
}