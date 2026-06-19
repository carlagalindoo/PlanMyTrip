using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlanMyTrip.BLL.Services;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Tests
{
    public class FakeExpenseRepository : IExpenseRepository
    {
        private List<Expense> expenses = new List<Expense>();
        public void Add(Expense expense) { expenses.Add(expense); }

     

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Expense> GetByTripId(int tripId)
        {
            return expenses.Where(e => e.TripId == tripId).ToList();
        }

        public void Update(Expense expense)
        {
            throw new NotImplementedException();
        }

        IEnumerable<Expense> IExpenseRepository.GetByTripId(int tripId)
        {
            return GetByTripId(tripId);
        }
    }

    public class FakeTripRepository : ITripRepository
    {
        private List<Trip> trips = new List<Trip>();
        public void Add(Trip trip)
        {
            trips.Add(trip);
        }
        public void Delete(int id)
        {
            trips.RemoveAll(t => t.Id == id);
        }

        public Trip? GetById(int id)
        {
            return trips.FirstOrDefault(t => t.Id == id);
        }
        public void Update(Trip trip)
        {

            var existing = GetById(trip.Id);
            if (existing != null)
            {
                existing.Title = trip.Title;
                existing.StartDate = trip.StartDate;
                existing.EndDate = trip.EndDate;
                existing.Budget = trip.Budget;
                existing.Items = trip.Items;
            }
        }
        public List<Trip> GetAllByUserId(int userId)
        {
            return trips.Where(t => t.UserId == userId).ToList();
        }
    }

    [TestClass]
    public class TripServiceTests
    {
        [TestMethod]
        public void TestCreateTrip()
        {
            FakeTripRepository tripRepo = new FakeTripRepository();
            FakeExpenseRepository expenseRepo = new FakeExpenseRepository();
            TripService service = new TripService(tripRepo, expenseRepo);

            Trip trip = new Trip(
                  1,
                  1,
                  "EuroTrip",
                  DateOnly.FromDateTime(DateTime.Now),
                  DateOnly.FromDateTime(DateTime.Now.AddDays(10)),
                  1000.00m
              );

            tripRepo.Add(trip);
            Expense expense1 = new Expense(1, 150.50m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Dinner")
            {
                TripId = 1
            };

            Expense expense2 = new Expense(2, 49.50m, DateOnly.FromDateTime(DateTime.Now), Category.Transportation, "Bus")
            {
                TripId = 1
            };

            Expense otherExpense = new Expense(3, 500.00m, DateOnly.FromDateTime(DateTime.Now), Category.Accommodation, "Hotel Budapest")
            {
                TripId = 2
            };

            trip.Items.Add(expense1);
            trip.Items.Add(expense2);
            decimal total = service.GetTotalCost(1);
            Assert.AreEqual(200.00m, total);

        }
        [TestMethod]
        public void TestGetTotalCost_TripNotFound_ThrowsException()
        {
            // Arrange
            FakeTripRepository tripRepo = new FakeTripRepository();
            FakeExpenseRepository expenseRepo = new FakeExpenseRepository();
            TripService service = new TripService(tripRepo, expenseRepo);

            // Act & Assert
            Assert.Throws<Exception>(() =>
            {
                service.GetTotalCost(999); //This doesnt exist
            });

        }
        [TestMethod]
        public void TestGetTotalCost_NegativeTripId_ThrowsException()
        {
           
            FakeTripRepository tripRepo = new FakeTripRepository();
            FakeExpenseRepository expenseRepo = new FakeExpenseRepository();
            TripService service = new TripService(tripRepo, expenseRepo);

           
            Assert.Throws<Exception>(() =>
            {
                service.GetTotalCost(-1);
            });
        }

        [TestMethod]
        public void TestGetTotalCost_TripIdZero_ThrowsException()
        {
            
            FakeTripRepository tripRepo = new FakeTripRepository();
            FakeExpenseRepository expenseRepo = new FakeExpenseRepository();
            TripService service = new TripService(tripRepo, expenseRepo);

           
            Assert.Throws<Exception>(() =>
            {
                service.GetTotalCost(0);
            });
        }

        [TestMethod]
        public void TestGetTotalCost_SingleItem_ReturnsItsAmount()
        {
        
            FakeTripRepository tripRepo = new FakeTripRepository();
            FakeExpenseRepository expenseRepo = new FakeExpenseRepository();
            TripService service = new TripService(tripRepo, expenseRepo);

            Trip trip = new Trip(
                1, 1, "Solo Trip",
                DateOnly.FromDateTime(DateTime.Now),
                DateOnly.FromDateTime(DateTime.Now.AddDays(3)),
                300.00m
            );

            trip.Items.Add(new Expense(1, 75.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Lunch") { TripId = 1 });
            tripRepo.Add(trip);

          
            decimal total = service.GetTotalCost(1);

          
            Assert.AreEqual(75.00m, total);
        }
    }
}