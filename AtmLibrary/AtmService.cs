namespace AtmLibrary;

// Аргументи подій для різних операцій
public class AuthEventArgs : EventArgs
{
    public string CardNumber { get; set; } = string.Empty;
    public bool Success { get; set; }
}

public class BalanceEventArgs : EventArgs
{
    public string CardNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

public class WithdrawEventArgs : EventArgs
{
    public string CardNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool Success { get; set; }
}

public class TransferEventArgs : EventArgs
{
    public string FromCard { get; set; } = string.Empty;
    public string ToCard { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool Success { get; set; }
}

public class DepositEventArgs : EventArgs
{
    public string CardNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool Success { get; set; }
}

/// <summary>
/// Сервіс операцій банкомату з подіями.
/// </summary>
public class AtmService
{
    public Bank Bank { get; }
    public AutomatedTellerMachine Atm { get; }
    public Account? CurrentAccount { get; private set; }

    // Події
    public event EventHandler<AuthEventArgs>? OnAuthentication;
    public event EventHandler<BalanceEventArgs>? OnBalanceViewed;
    public event EventHandler<WithdrawEventArgs>? OnWithdraw;
    public event EventHandler<TransferEventArgs>? OnTransfer;
    public event EventHandler<DepositEventArgs>? OnDeposit;

    public AtmService(Bank bank, AutomatedTellerMachine atm)
    {
        Bank = bank;
        Atm = atm;
    }

    public bool Authenticate(string cardNumber, string pin)
    {
        var account = Bank.FindAccount(cardNumber);
        bool success = account != null && account.CheckPin(pin);
        if (success)
            CurrentAccount = account;

        OnAuthentication?.Invoke(this, new AuthEventArgs { CardNumber = cardNumber, Success = success });
        return success;
    }

    public void Logout()
    {
        CurrentAccount = null;
    }

    public decimal? GetBalance()
    {
        if (CurrentAccount == null) return null;
        decimal balance = CurrentAccount.Balance;
        OnBalanceViewed?.Invoke(this, new BalanceEventArgs { CardNumber = CurrentAccount.CardNumber, Balance = balance });
        return balance;
    }

    public bool Withdraw(decimal amount)
    {
        if (CurrentAccount == null) return false;
        if (amount <= 0 || amount > CurrentAccount.Balance || amount > Atm.CashAmount)
        {
            OnWithdraw?.Invoke(this, new WithdrawEventArgs { CardNumber = CurrentAccount.CardNumber, Amount = amount, Success = false });
            return false;
        }
        CurrentAccount.Balance -= amount;
        Atm.CashAmount -= amount;
        OnWithdraw?.Invoke(this, new WithdrawEventArgs { CardNumber = CurrentAccount.CardNumber, Amount = amount, Success = true });
        return true;
    }

    public bool Deposit(decimal amount)
    {
        if (CurrentAccount == null) return false;
        if (amount <= 0)
        {
            OnDeposit?.Invoke(this, new DepositEventArgs { CardNumber = CurrentAccount.CardNumber, Amount = amount, Success = false });
            return false;
        }
        CurrentAccount.Balance += amount;
        Atm.CashAmount += amount;
        OnDeposit?.Invoke(this, new DepositEventArgs { CardNumber = CurrentAccount.CardNumber, Amount = amount, Success = true });
        return true;
    }

    public bool Transfer(string toCardNumber, decimal amount)
    {
        if (CurrentAccount == null) return false;
        var toAccount = Bank.FindAccount(toCardNumber);
        if (toAccount == null || amount <= 0 || amount > CurrentAccount.Balance)
        {
            OnTransfer?.Invoke(this, new TransferEventArgs
            {
                FromCard = CurrentAccount.CardNumber,
                ToCard = toCardNumber,
                Amount = amount,
                Success = false
            });
            return false;
        }
        CurrentAccount.Balance -= amount;
        toAccount.Balance += amount;
        OnTransfer?.Invoke(this, new TransferEventArgs
        {
            FromCard = CurrentAccount.CardNumber,
            ToCard = toCardNumber,
            Amount = amount,
            Success = true
        });
        return true;
    }
}
