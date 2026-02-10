using System.Collections.ObjectModel;

namespace personalFinanceManager.Entities;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public Collection<Service> Services { get; set; }
    public Collection<Transaction> Transactions { get; set; }
}
