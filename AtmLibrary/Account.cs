namespace AtmLibrary;

/// <summary>
/// Картковий рахунок клієнта.
/// </summary>
public class Account
{
    public string CardNumber { get; set; } = string.Empty;
    public string Pin { get; set; } = string.Empty;
    public string OwnerLastName { get; set; } = string.Empty;
    public string OwnerFirstName { get; set; } = string.Empty;
    public decimal Balance { get; set; }

    public string FullName => $"{OwnerLastName} {OwnerFirstName}";

    public Account() { }

    public Account(string cardNumber, string pin, string lastName, string firstName, decimal balance)
    {
        CardNumber = cardNumber;
        Pin = pin;
        OwnerLastName = lastName;
        OwnerFirstName = firstName;
        Balance = balance;
    }

    public bool CheckPin(string pin) => Pin == pin;
}
