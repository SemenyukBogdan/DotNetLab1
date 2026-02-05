namespace AtmLibrary;

/// <summary>
/// Банк: назва та список банкоматів і рахунків.
/// </summary>
public class Bank
{
    public string Name { get; set; } = string.Empty;
    public List<AutomatedTellerMachine> Atms { get; } = new();
    public List<Account> Accounts { get; } = new();

    public Bank() { }

    public Bank(string name)
    {
        Name = name;
    }

    public Account? FindAccount(string cardNumber)
    {
        return Accounts.FirstOrDefault(a => a.CardNumber == cardNumber);
    }
}
