using personalFinanceManager.Entities;
using System.ComponentModel.DataAnnotations;

namespace personalFinanceManager.Models
{
    public class ServiceVM
    {
        public int ServiceId { get; set; }
        public int UserId { get; set; }

        [Required]
        public string ServiceName { get; set; }

        [Required]
        public string Type { get; set; }
    }
}
