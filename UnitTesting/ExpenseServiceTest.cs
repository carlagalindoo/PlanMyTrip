using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlanMyTrip.BLL.Services;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Tests
{
    public class FakeExpenseRepositoryForExpenseService : IExpenseRepository
    {
        private List<Expense> _expenses = new List<Expense>();

        public void Add(Expense expense)
        {
            _expenses.Add(expense);
        }

        public void Delete(int id)
        {
            _expenses.RemoveAll(e => e.Id == id);
        }

        public List<Expense> GetByTripId(int tripId)
        {
            return _expenses.Where(e => e.TripId == tripId).ToList();
        }

        public void Update(Expense expense)
        {
            var existing = _expenses.FirstOrDefault(e => e.Id == expense.Id);
            if (existing != null)
            {
                existing.Amount = expense.Amount;
                existing.Date = expense.Date;
                existing.Category = expense.Category;
                existing.Description = expense.Description;
            }
        }

        IEnumerable<Expense> IExpenseRepository.GetByTripId(int tripId)
        {
            return GetByTripId(tripId);
        }
    }

    [TestClass]
    public class ExpenseServiceTests
    {
        

        [TestMethod]
        public void GetTotalByCategory_ReturnsCorrectSum_ForMatchingCategory()
        {
           
            var expenseRepo = new FakeExpenseRepositoryForExpenseService();
            var service = new ExpenseService(expenseRepo);

            expenseRepo.Add(new Expense(1, 30.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Lunch") { TripId = 1 });
            expenseRepo.Add(new Expense(2, 20.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Breakfast") { TripId = 1 });
            expenseRepo.Add(new Expense(3, 100.00m, DateOnly.FromDateTime(DateTime.Now), Category.Accommodation, "Hotel") { TripId = 1 });

        
            decimal total = service.GetTotalByCategory(1, Category.Food);

          
            Assert.AreEqual(50.00m, total);
        }

        [TestMethod]
        public void GetTotalByCategory_ReturnsZero_WhenNoCategoryMatchExists()
        {
        
            var expenseRepo = new FakeExpenseRepositoryForExpenseService();
            var service = new ExpenseService(expenseRepo);

            expenseRepo.Add(new Expense(1, 80.00m, DateOnly.FromDateTime(DateTime.Now), Category.Accommodation, "Hostel") { TripId = 1 });

          
            decimal total = service.GetTotalByCategory(1, Category.Transportation);

            
            Assert.AreEqual(0.00m, total);
        }

        [TestMethod]
        public void GetTotalByCategory_IgnoresExpensesFromOtherTrips()
        {
         
            var expenseRepo = new FakeExpenseRepositoryForExpenseService();
            var service = new ExpenseService(expenseRepo);

            expenseRepo.Add(new Expense(1, 60.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Dinner") { TripId = 1 });
            expenseRepo.Add(new Expense(2, 999.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Fancy dinner") { TripId = 2 });

          
            decimal total = service.GetTotalByCategory(1, Category.Food);

           
            Assert.AreEqual(60.00m, total);
        }

        [TestMethod]
        public void GetTotalByCategory_ReturnsZero_WhenTripHasNoExpenses()
        {
         
            var expenseRepo = new FakeExpenseRepositoryForExpenseService();
            var service = new ExpenseService(expenseRepo);

          
            decimal total = service.GetTotalByCategory(42, Category.Food);

            
            Assert.AreEqual(0.00m, total);
        }

        [TestMethod]
        public void GetTotalByCategory_SumsOnlyMatchingCategory_WhenMultipleCategoriesExist()
        {
            
            var expenseRepo = new FakeExpenseRepositoryForExpenseService();
            var service = new ExpenseService(expenseRepo);

            expenseRepo.Add(new Expense(1, 15.00m, DateOnly.FromDateTime(DateTime.Now), Category.Food, "Snack") { TripId = 1 });
            expenseRepo.Add(new Expense(2, 45.00m, DateOnly.FromDateTime(DateTime.Now), Category.Transportation, "Train") { TripId = 1 });
            expenseRepo.Add(new Expense(3, 200.00m, DateOnly.FromDateTime(DateTime.Now), Category.Accommodation, "Airbnb") { TripId = 1 });
            expenseRepo.Add(new Expense(4, 25.00m, DateOnly.FromDateTime(DateTime.Now), Category.Transportation, "Bus") { TripId = 1 });

            
            decimal total = service.GetTotalByCategory(1, Category.Transportation);

           
            Assert.AreEqual(70.00m, total);
        }

            [TestMethod]
            public void GetTotalByCategory_DuplicateExpense_IsCountedTwice()
            {
               
                var expenseRepo = new FakeExpenseRepositoryForExpenseService();
                var service = new ExpenseService(expenseRepo);

                var expense = new Expense(1, 50.00m, DateOnly.FromDateTime(DateTime.Now), Category.Transportation, "Train") { TripId = 1 };

                
                expenseRepo.Add(expense);
                expenseRepo.Add(expense);

               
                decimal total = service.GetTotalByCategory(1, Category.Transportation);

                
                Assert.AreEqual(100.00m, total);
            }

            
        }
    }