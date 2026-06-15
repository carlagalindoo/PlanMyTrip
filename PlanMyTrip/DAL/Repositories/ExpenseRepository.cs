 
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
            using var command = new SqlCommand("SELECT Id, trip_id, description, amount, date, category FROM Expense WHERE trip_id = @trip_id",connection);
            command.Parameters.AddWithValue("@trip_id", tripId);


            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = (int)reader["id"];
                var description = reader["description"].ToString();
                var amount = (decimal)reader["amount"];
                var date = DateOnly.FromDateTime((DateTime)reader["date"]);
                var category = (Category)int.Parse(reader["category"].ToString());


                var expense = new Expense(id, amount, date, category, description);
                expense.TripId = (int)reader["trip_id"];// Set the TripId property of the Expense object
                expenses.Add(expense);

            }
            return expenses;
        }

        public void Add(Expense expense)
        {
            using(SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using var command = new SqlCommand("INSERT INTO Expense (trip_id, description, amount, date, category) VALUES (@trip_id, @id, @description, @amount, @date, @category)", connection);
                command.Parameters.AddWithValue("@trip_id", expense.TripId);
               
                command.Parameters.AddWithValue("@description", expense.Description);
                command.Parameters.AddWithValue("@amount", expense.Amount);
                command.Parameters.AddWithValue("@date", expense.Date.ToDateTime(TimeOnly.MinValue));
                command.Parameters.AddWithValue("@category", (int)expense.Category);
                command.ExecuteNonQuery();
            }
        }
        public void Update(Expense expense)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Expense SET trip_id = @trip_id, description = @description, amount = @amount, date = @date, category = @category WHERE id = @id", connection);

            command.Parameters.AddWithValue("@trip_id", expense.TripId);
            command.Parameters.AddWithValue("@id", expense.Id);
            command.Parameters.AddWithValue("@description", expense.Description);
            command.Parameters.AddWithValue("@amount", expense.Amount);
            command.Parameters.AddWithValue("@date", expense.Date.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@category", (int)expense.Category);
            command.ExecuteNonQuery();


        }
        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Expense WHERE id = @id", connection);
            command.Parameters.AddWithValue("@id", id); //we use addwithvalue in delete because we need to specify which expense to delete based on its Id
            command.ExecuteNonQuery();
        }




    }
}
