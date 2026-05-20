 
using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.DAL.Repositories

{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly string _connectionString;
        public ExpenseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public IEnumerable<Expense> GetByTripId(int tripId)
        {
            var expenses = new List<Expense>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT Id, Trip_id, Description, Amount, Date, Category FROM Expense WHERE Trip_id = @trip_id",connection);
            command.Parameters.AddWithValue("@trip_id", tripId);


            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = (int)reader["Id"];
                var description = reader["Description"].ToString();
                var amount = (decimal)reader["Amount"];
                var date = DateOnly.FromDateTime((DateTime)reader["Date"]);
                var category = (Category)reader["Category"]; 

                
                var expense = new Expense(id, amount, date, category, description);
                expense.TripId = (int)reader["TripId"];// Set the TripId property of the Expense object
                expenses.Add(expense);

            }
            return expenses;
        }

        public void Add(Expense expense)
        {
            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using var command = new SqlCommand("INSERT INTO Expense (Trip_id, Description, Amount, Date, Category) VALUES (@trip_id, @Description, @Amount, @Date, @Category)", connection);
                command.Parameters.AddWithValue("@trip_id", expense.TripId);
                command.Parameters.AddWithValue("@Description", expense.Description);
                command.Parameters.AddWithValue("@Amount", expense.Amount);
                command.Parameters.AddWithValue("@Date", expense.Date.ToDateTime(TimeOnly.MinValue));
                command.Parameters.AddWithValue("@Category", (int)expense.Category);
                command.ExecuteNonQuery();
            }
        }
        public void Update(Expense expense)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Expense SET Trip_id = @trip_id, Description = @Description, Amount = @Amount, Date = @Date, Category = @Category WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", expense.Id);
            command.Parameters.AddWithValue("@trip_id", expense.TripId);
            command.Parameters.AddWithValue("@Description", expense.Description);
            command.Parameters.AddWithValue("@Amount", expense.Amount);
            command.Parameters.AddWithValue("@Date", expense.Date.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@Category", (int)expense.Category);
            command.ExecuteNonQuery();


        }
        public void Delete(Expense expense)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Expenses WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", expense.Id); //we use addwithvalue in delete because we need to specify which expense to delete based on its Id
            command.ExecuteNonQuery();
        }




    }
}
