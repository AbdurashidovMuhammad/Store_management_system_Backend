namespace Core.Entities;

public class Audit_Log
{
    public int Id { get; set; }
    public int User_Id { get; set; }
    public string Action { get; set; }
    public string Details { get; set; }
    public DateTime Timestamp { get; set; }

    public User User { get; set; }
}
