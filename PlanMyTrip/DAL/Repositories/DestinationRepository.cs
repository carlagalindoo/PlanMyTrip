using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;
using System.Reflection.Metadata;

namespace PlanMyTrip.DAL.Repositories
{
    public class Destinationrepository : IDestinationRepository
    {

        private readonly string _connectionString;
        
        public Destinationrepository(string connectionString)
        {

            _connectionString = connectionString;
        }
        

    }
}
