using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimchaFund.Data
{
    public class Simcha
    {
        public int SimchaId { get; set; }
        public string SimchaName { get; set; }
        public DateTime SimchaDate { get; set; }
        public decimal TotalContributed { get; set; }
        public int ContributorsCount { get; set; }
    }
    public class Contributor
    {
        public int ContributorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public bool Include { get; set; }
        public decimal ContributorBalance { get; set; }
        public bool AlwaysIncluded { get; set; }
        public decimal ContributeAmount { get; set; }
    }

    public class Contribution
    {
        public int ContributorId { get; set; }
        public decimal ContributeAmount { get; set; }
    }

    public class Actions
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    public class SqlManager
    {
        private string _connectionString = @"Data Source=.\sqlexpress; Initial Catalog=SimchaFund; Integrated Security=true;";


        public List<Simcha> GetAllSimchas()
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT 
    st.SimchaID,
    st.SimchaName,
	st.SimchaDate,
    Count(c.ContributorID) AS ContributorsCount,
	SUM(c.ContributeAmount) AS TotalContributed
FROM SimchaTable st
Left JOIN Contributions c
    ON st.SimchaID = c.SimchaID
GROUP BY 
    st.SimchaID,
    st.SimchaName,
    st.SimchaDate;";

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            List<Simcha> simchas = new();

            while (reader.Read())
            {
                simchas.Add(new Simcha
                {
                    SimchaId = (int)reader["SimchaID"],
                    SimchaName = (string)reader["SimchaName"],
                    SimchaDate = (DateTime)reader["SimchaDate"],
                    TotalContributed = reader["TotalContributed"] == DBNull.Value ? 0 : (decimal)reader["TotalContributed"],
                    ContributorsCount = reader["ContributorsCount"] == DBNull.Value ? 0 : (int)reader["ContributorsCount"]
                });
            }

            return simchas;
        }

        public void AddSimcha(Simcha simcha)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO SimchaTable (SimchaName, SimchaDate)
        VALUES (@name, @date);";

            cmd.Parameters.AddWithValue("@name", simcha.SimchaName);
            cmd.Parameters.AddWithValue("@date", simcha.SimchaDate);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public int GetTotalContributorsCount()
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"SELECT COUNT(*) FROM Contributors;";

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }


        public List<Contributor> GetContributorsForSimcha(int simchaId)
        {
            var contributorsDict = new Dictionary<int, Contributor>();

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmdContribs = conn.CreateCommand();
            conn.Open();

            cmdContribs.CommandText = @"
            SELECT
                c.ContributorID,
                c.FirstName,
                c.LastName,
                c.PhoneNumber,
                c.AlwaysIncluded,
                SUM(cd.DepositAmount) AS TotalDeposits
            FROM Contributors c
            LEFT JOIN ContributorsDeposits cd ON c.ContributorID = cd.ContributorID
            GROUP BY
                c.ContributorID,
                c.FirstName,
                c.LastName,
                c.PhoneNumber,
                c.AlwaysIncluded";

            using SqlDataReader reader = cmdContribs.ExecuteReader();

            while (reader.Read())
            {
                decimal totalDeposits = reader["TotalDeposits"] == DBNull.Value ? 0 : (decimal)reader["TotalDeposits"];

                var contributor = new Contributor
                {
                    ContributorId = (int)reader["ContributorID"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    PhoneNumber = (string)reader["PhoneNumber"],
                    AlwaysIncluded = (bool)reader["AlwaysIncluded"],
                    ContributorBalance = totalDeposits
                };

                contributorsDict[contributor.ContributorId] = contributor;
            }
            reader.Close();



            using SqlCommand cmdContribAmounts = conn.CreateCommand();

            cmdContribAmounts.CommandText = @"
            SELECT ContributorID, ContributeAmount 
            FROM Contributions
            WHERE SimchaID = @SimchaID";


            cmdContribAmounts.Parameters.AddWithValue("@SimchaID", simchaId);

            using SqlDataReader reader2 = cmdContribAmounts.ExecuteReader();

            while (reader2.Read())
            {
                int contributorId = (int)reader2["ContributorID"];
                decimal Contributed = reader2["ContributeAmount"] == DBNull.Value ? 0 : (decimal)reader2["ContributeAmount"];

                if (contributorsDict.TryGetValue(contributorId, out Contributor contributor))
                {
                    contributor.ContributeAmount = Contributed;
                    contributor.Include = Contributed > 0;
                    contributor.ContributorBalance -= Contributed; // adjust balance by contributions
                }
            }
            reader2.Close();

            return contributorsDict.Values.ToList();
        }


        public List<Contributor> GetContributors()
        {
            List<Contributor> contributors = new();

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        SELECT
            c.ContributorID,
            c.FirstName,
            c.LastName,
            c.PhoneNumber,
            c.AlwaysIncluded,
            SUM(cd.DepositAmount) AS TotalDeposits,
            SUM(con.ContributeAmount) AS TotalContributions
        FROM Contributors c
        LEFT JOIN ContributorsDeposits cd ON c.ContributorID = cd.ContributorID
        LEFT JOIN Contributions con ON c.ContributorID = con.ContributorID
        GROUP BY
            c.ContributorID,
            c.FirstName,
            c.LastName,
            c.PhoneNumber,
            c.AlwaysIncluded";

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                decimal totalDeposits = reader["TotalDeposits"] == DBNull.Value ? 0 : (decimal)reader["TotalDeposits"];
                decimal totalContributions = reader["TotalContributions"] == DBNull.Value ? 0 : (decimal)reader["TotalContributions"];

                contributors.Add(new Contributor
                {
                    ContributorId = (int)reader["ContributorID"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    PhoneNumber = (string)reader["PhoneNumber"],
                    AlwaysIncluded = (bool)reader["AlwaysIncluded"],
                    ContributorBalance = totalDeposits - totalContributions
                });
            }
            return contributors;
        }


        public void AddContributor(Contributor contributor)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO Contributors (FirstName, LastName, PhoneNumber, AlwaysIncluded)
        VALUES (@FirstName, @LastName, @PhoneNumber, @AlwaysIncluded);

        SELECT CAST(SCOPE_IDENTITY() AS INT);
    ";

            cmd.Parameters.AddWithValue("@FirstName", contributor.FirstName);
            cmd.Parameters.AddWithValue("@LastName", contributor.LastName);
            cmd.Parameters.AddWithValue("@PhoneNumber", contributor.PhoneNumber);
            cmd.Parameters.AddWithValue("@AlwaysIncluded", contributor.AlwaysIncluded);

            conn.Open();

            int contributorId = (int)cmd.ExecuteScalar();

            // if always included, add $5 contribution to every simcha
            if (contributor.AlwaysIncluded)
            {
                using SqlCommand contributionCmd = conn.CreateCommand();

                contributionCmd.CommandText = @"
            INSERT INTO Contributions (ContributorID, SimchaID, ContributeAmount)
            SELECT @ContributorID, SimchaID, 5
            FROM SimchaTable;
        ";

                contributionCmd.Parameters.AddWithValue("@ContributorID", contributorId);

                contributionCmd.ExecuteNonQuery();
            }
        }


        public void UpdateContributions(int simchaId, List<Contribution> contributions)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            conn.Open();

            cmd.CommandText = @"
        DELETE FROM Contributions
        WHERE SimchaID = @SimchaID";

            cmd.Parameters.AddWithValue("@SimchaID", simchaId);
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"
        INSERT INTO Contributions (ContributorID, SimchaID, ContributeAmount)
        VALUES (@ContributorID, @SimchaID, @Amount)";

            foreach (var contribution in contributions)
            {
                if (contribution.ContributeAmount <= 0)
                {
                    continue;
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@SimchaID", simchaId);
                cmd.Parameters.AddWithValue("@ContributorID", contribution.ContributorId);
                cmd.Parameters.AddWithValue("@Amount", contribution.ContributeAmount);

                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateContributor(Contributor contributor)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
UPDATE Contributors
SET FirstName = @FirstName,
    LastName = @LastName,
    PhoneNumber = @PhoneNumber,
    AlwaysIncluded = @AlwaysIncluded
WHERE ContributorId = @ContributorId;";

            cmd.Parameters.AddWithValue("@FirstName", contributor.FirstName);
            cmd.Parameters.AddWithValue("@LastName", contributor.LastName);
            cmd.Parameters.AddWithValue("@PhoneNumber", contributor.PhoneNumber);
            cmd.Parameters.AddWithValue("@AlwaysIncluded", contributor.AlwaysIncluded);
            cmd.Parameters.AddWithValue("@ContributorId", contributor.ContributorId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }


        public void AddDeposit(int contributorId, decimal amount)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO ContributorsDeposits (ContributorID, DepositAmount, DepositDate)
        VALUES (@ContributorID, @Amount, @DepositDate);
    ";

            cmd.Parameters.AddWithValue("@ContributorID", contributorId);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@DepositDate", DateTime.Now);

            conn.Open();
            cmd.ExecuteNonQuery();
        }


        public List<Actions> GetContributorHistory(int contributorId)
        {
            List<Actions> actions = new();

            using SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();

            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
            SELECT DepositDate, DepositAmount
            FROM ContributorsDeposits
            WHERE ContributorID = @ContributorID";

                cmd.Parameters.AddWithValue("@ContributorID", contributorId);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    actions.Add(new Actions
                    {
                        Name = "Deposit",
                        Date = (DateTime)reader["DepositDate"],
                        Amount = (decimal)reader["DepositAmount"]
                    });
                }
            }

            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
            SELECT s.SimchaName, s.simchaDate, c.ContributeAmount
            FROM Contributions c
            INNER JOIN SimchaTable s ON c.SimchaID = s.SimchaID
            WHERE c.ContributorID = @ContributorID";

                cmd.Parameters.AddWithValue("@ContributorID", contributorId);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    actions.Add(new Actions
                    {
                        Name = (string)reader["SimchaName"],
                        Date = (DateTime)reader["simchaDate"],
                        Amount = -(decimal)reader["ContributeAmount"]
                    });
                }
            }

            return actions.OrderByDescending(a => a.Date).ToList();
        }


    }

}
