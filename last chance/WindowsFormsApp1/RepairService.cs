using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class RepairService
    {
        private Db db = new Db();

        public void AddTransaction(Transaction t)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Transactions (Date, Description, Amount, Category) VALUES (@d, @desc, @a, @c)",
                    conn);

                cmd.Parameters.AddWithValue("@d", t.Дата);
                cmd.Parameters.AddWithValue("@desc", t.Описание);
                cmd.Parameters.AddWithValue("@a", t.Сумма);
                cmd.Parameters.AddWithValue("@c", t.Категории);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Transaction> GetAllTransactions()
        {
            var list = new List<Transaction>();

            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Transactions", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Transaction
                    {
                        Id = (int)reader["Id"],
                        Дата = (DateTime)reader["Date"],
                        Описание = reader["Description"].ToString(),
                        Сумма = (decimal)reader["Amount"],
                        Категории = reader["Category"].ToString()
                    });
                }
            }

            return list;
        }

        public List<Transaction> GetTransactionsByCategory(string category)
        {
            var list = new List<Transaction>();

            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT * FROM Transactions WHERE Category = @c", conn);

                cmd.Parameters.AddWithValue("@c", category);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Transaction
                    {
                        Id = (int)reader["Id"],
                        Дата = (DateTime)reader["Date"],
                        Описание = reader["Description"].ToString(),
                        Сумма = (decimal)reader["Amount"],
                        Категории = reader["Category"].ToString()
                    });
                }
            }

            return list;
        }

        public void SetBudgetPlan(string category, decimal amount)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM Budgets WHERE Category = @c)
    UPDATE Budgets SET PlannedAmount = @a WHERE Category = @c
ELSE
    INSERT INTO Budgets (Category, PlannedAmount) VALUES (@c, @a)", conn);

                cmd.Parameters.AddWithValue("@c", category);
                cmd.Parameters.AddWithValue("@a", amount);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Budget> GetBudgetPlans()
        {
            var list = new List<Budget>();

            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Budgets", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Budget
                    {
                        Category = reader["Category"].ToString(),
                        PlannedAmount = (decimal)reader["PlannedAmount"]
                    });
                }
            }

            return list;
        }

        public decimal GetActualSpending(string category)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount),0) FROM Transactions WHERE Category=@c AND Amount < 0",
                    conn);

                cmd.Parameters.AddWithValue("@c", category);

                return Math.Abs((decimal)cmd.ExecuteScalar());
            }
        }

        public decimal GetTotalBalance()
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount),0) FROM Transactions",
                    conn);

                return (decimal)cmd.ExecuteScalar();
            }
        }
    }
}