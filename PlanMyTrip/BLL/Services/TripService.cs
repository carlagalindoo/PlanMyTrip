using PlanMyTrip.DAL.Repositories;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;


namespace PlanMyTrip.BLL.Services
{
    public class TripService
    {
        private readonly ITripRepository tripRepository;
        private readonly IExpenseRepository expenseRepository;

        public TripService(ITripRepository tripRepository, IExpenseRepository expenseRepository)
        {
            this.tripRepository = tripRepository;
            this.expenseRepository = expenseRepository;
        }

        public decimal GetTotalCost (int tripId)
        {
            var trip = tripRepository.GetById(tripId);
            if (trip == null)
                throw new Exception("Trip not found");

            decimal total = trip.Items.Sum(item => item.GetCost());  
            return total;
        }
    }
}
