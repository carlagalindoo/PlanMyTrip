using PlanMyTrip.Domain.Models;
namespace PlanMyTrip.Domain.Interfaces

    //This interface is not used, just for potential future use
{
    public interface ITripItem
    {
        
        int Id { get; set; }
        

       
        decimal GetCost(); 
    } 
    
}
