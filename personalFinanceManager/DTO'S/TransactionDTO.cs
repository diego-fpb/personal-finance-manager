using personalFinanceManager.Entities;
using System.ComponentModel.DataAnnotations;

namespace personalFinanceManager.DTO_S
{
    public class TransactionDTO
    {
        public int ServiceId { get; set; }
        
        public int UserId { get; set; }
        
        public string? Comment { get; set; }
        
        public string? Date { get; set; }
        
        public decimal TotalAmount { get; set; }
    }
}
