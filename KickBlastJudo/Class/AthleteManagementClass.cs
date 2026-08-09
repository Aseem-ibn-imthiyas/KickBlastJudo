using System;
using System.Windows.Forms;
using static KickBlastJudo.Class.CommonClass;

namespace KickBlastJudo.Class
{
    internal class AthleteManagementClass : CommonClass
    {

        public int AthleteID { get; set; }

        public string AthleteName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string NIC { get; set; }

        public DateTime DOB { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string Address { get; set; }

        public DataGridView dataGridView { get; set; }


        public void insert()
        {
            string sql =

            "INSERT INTO AthleteRegistration " +

            "(AthleteName,Email,Phone,NIC,DOB,Age,Gender,Address) " +

            "VALUES " +

            "('" + AthleteName + "','" +
            Email + "','" +
            Phone + "','" +
            NIC + "','" +
            DOB + "','" +
            Age + "','" +
            Gender + "','" +
            Address + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }


        public void update()
        {
            string sql =

            "UPDATE AthleteRegistration SET " +

            "AthleteName = '" + AthleteName + "', " +

            "Email = '" + Email + "', " +

            "Phone = '" + Phone + "', " +

            "NIC = '" + NIC + "', " +

            "DOB = '" + DOB + "', " +

            "Age = '" + Age + "', " +

            "Gender = '" + Gender + "', " +

            "Address = '" + Address + "' " +

            "WHERE AthleteID = '" + AthleteID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }




        public void delete()
        {
            string sql =

            "DELETE FROM AthleteRegistration " +

            "WHERE AthleteID = '" + AthleteID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }


        public void View()
        {
            string sql =

            "SELECT * FROM AthleteRegistration";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}