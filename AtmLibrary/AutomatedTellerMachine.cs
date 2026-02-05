namespace AtmLibrary;

/// <summary>
/// Моделює роботу банкомата.
/// </summary>
public class AutomatedTellerMachine
{
    public string Id { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal CashAmount { get; set; }

    public Bank? Bank { get; set; }

    public AutomatedTellerMachine() { }

    public AutomatedTellerMachine(string id, string address, decimal cashAmount)
    {
        Id = id;
        Address = address;
        CashAmount = cashAmount;
    }
}
