using Microsoft.EntityFrameworkCore;
using PlanMyTrip.Models;


namespace PlanMyTrip.Models
{
    public class Trip
    {
        private int id;
        private string title;
        private DateOnly startDate;
        private DateOnly endDate;
        private decimal budget;


        private int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }
         public DateOnly StartDate
        {
             get { return startDate; }
             set { startDate = value; }

        }

        public DateOnly EndDate
        {
            get { return endDate; }
            set { endDate = value; }
        }

        public decimal Budget
        {
            get { return budget; }
            set { budget = value; }
        }
    }
}
