namespace personalFinanceManager.Entities;

public class Service
{
    public int ServiceId { get; set; }
    public int UserId { get; set; }
    public string ServiceName { get; set; }
    public string Type { get; set; }
    public User User { get; set; }
}
