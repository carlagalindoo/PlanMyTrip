 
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
            using var command = new SqlCommand("SELECT Id, TripId, Title, Amount, Date, Category FROM Expense WHERE TripId = @tripId",connection);
            command.Parameters.AddWithValue("@tripId", tripId);


            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = (int)reader["Id"];
                var title = reader["Title"].ToString();
                var amount = (decimal)reader["Amount"];
                var date = DateOnly.FromDateTime((DateTime)reader["Date"]);
                var category = (Category)reader["Category"]; 

                
                var expense = new Expense(id, amount, date, category);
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
                using var command = new SqlCommand("INSERT INTO Expenses (TripId, Name, Amount) VALUES (@TripId, @Name, @Amount)", connection);
                command.Parameters.AddWithValue("@TripId", expense.TripId);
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
            using var command = new SqlCommand("UPDATE Expenses SET TripId = @TripId, Amount = @Amount, Date = @Date, Category = @Category WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", expense.Id);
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
