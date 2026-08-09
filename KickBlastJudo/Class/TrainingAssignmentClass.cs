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
    internal class TrainingAssignmentClass : CommonClass
    {

        public int TrainingID { get; set; }

        public int AthleteID { get; set; }

        public int CoachID { get; set; }

        public string TrainingPlan { get; set; }

        public double CurrentWeight { get; set; }

        public string WeightCategory { get; set; }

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





        public void GenerateWeightCategory()
        {
            if (CurrentWeight <= 66)
            {
                WeightCategory = "Flyweight";
            }

            else if (CurrentWeight <= 73)
            {
                WeightCategory = "Lightweight";
            }

            else if (CurrentWeight <= 81)
            {
                WeightCategory = "Light-Middleweight";
            }

            else if (CurrentWeight <= 90)
            {
                WeightCategory = "Middleweight";
            }

            else if (CurrentWeight <= 100)
            {
                WeightCategory = "Light-Heavyweight";
            }

            else
            {
                WeightCategory = "Heavyweight";
            }
        }









        public void insert()
        {
            GenerateWeightCategory();

            string sql =

            "INSERT INTO TrainingAssignment " +

            "(AthleteID,CoachID,TrainingPlan,CurrentWeight,WeightCategory,RegisteredDate) " +

            "VALUES " +

            "('" + AthleteID + "','" +
            CoachID + "','" +
            TrainingPlan + "','" +
            CurrentWeight + "','" +
            WeightCategory + "','" +
            DateTime.Now.ToString("yyyy-MM-dd") + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }



        public void update()
        {
            GenerateWeightCategory();

            string sql =

            "UPDATE TrainingAssignment SET " +

            "AthleteID = '" + AthleteID + "', " +

            "CoachID = '" + CoachID + "', " +

            "TrainingPlan = '" + TrainingPlan + "', " +

            "CurrentWeight = '" + CurrentWeight + "', " +

            "WeightCategory = '" + WeightCategory + "' " +

            "WHERE TrainingID = '" + TrainingID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }


        public void delete()
        {
            string sql =

            "DELETE FROM TrainingAssignment " +

            "WHERE TrainingID = '" + TrainingID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }


        public void View()
        {
            string sql =

            "SELECT " +

            "TA.TrainingID, " +

            "AR.AthleteName, " +

            "CR.CoachName, " +

            "TA.TrainingPlan, " +

            "TA.CurrentWeight, " +

            "TA.WeightCategory, " +

            "TA.RegisteredDate " +

            "FROM TrainingAssignment TA " +

            "INNER JOIN AthleteRegistration AR " +

            "ON TA.AthleteID = AR.AthleteID " +

            "INNER JOIN CoachRegistration CR " +

            "ON TA.CoachID = CR.CoachID";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}
