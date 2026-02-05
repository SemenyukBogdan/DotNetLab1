using AtmLibrary;

var bank = new Bank("ПриватБанк");
var atm = new AutomatedTellerMachine("ATM-001", "вул. Хрещатик 1", 100000);
bank.Atms.Add(atm);
atm.Bank = bank;
bank.Accounts.Add(new Account("4111111111111111", "1234", "Іваненко", "Петро", 5000));
bank.Accounts.Add(new Account("4222222222222222", "5678", "Петренко", "Марія", 12000));

var atmService = new AtmService(bank, atm);
atmService.OnAuthentication += (s, e) =>
    Console.WriteLine(e.Success ? "Повідомлення: Вхід виконано успішно." : "Повідомлення: Невірний номер картки або ПІН-код.");
atmService.OnBalanceViewed += (s, e) =>
    Console.WriteLine($"Повідомлення: Баланс на картці {e.CardNumber}: {e.Balance:N2} грн.");
atmService.OnWithdraw += (s, e) =>
    Console.WriteLine(e.Success ? $"Повідомлення: Знято {e.Amount:N2} грн." : "Повідомлення: Помилка зняття коштів.");
atmService.OnTransfer += (s, e) =>
    Console.WriteLine(e.Success ? $"Повідомлення: Переказ {e.Amount:N2} грн. на картку {e.ToCard} виконано." : "Повідомлення: Помилка переказу.");
atmService.OnDeposit += (s, e) =>
    Console.WriteLine(e.Success ? $"Повідомлення: На рахунок зараховано {e.Amount:N2} грн." : "Повідомлення: Помилка поповнення.");

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Банкомат (консоль) ===\n");

while (true)
{
    if (atmService.CurrentAccount == null)
    {
        Console.Write("Номер картки: ");
        var card = Console.ReadLine()?.Trim() ?? "";
        Console.Write("ПІН-код: ");
        var pin = Console.ReadLine() ?? "";
        if (string.IsNullOrEmpty(card) || string.IsNullOrEmpty(pin))
        {
            Console.WriteLine("Введіть номер картки та ПІН.\n");
            continue;
        }
        if (!atmService.Authenticate(card, pin))
            continue;
        Console.WriteLine("Ви увійшли в систему.\n");
    }

    var acc = atmService.CurrentAccount!;
    Console.WriteLine("1 - Переглянути баланс");
    Console.WriteLine("2 - Зняти готівку");
    Console.WriteLine("3 - Поповнити рахунок");
    Console.WriteLine("4 - Переказати на іншу картку");
    Console.WriteLine("5 - Вийти");
    Console.Write("Оберіть дію: ");
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            atmService.GetBalance();
            break;
        case "2":
            Console.Write("Сума для зняття: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal w) && w > 0)
                atmService.Withdraw(w);
            else
                Console.WriteLine("Невірна сума.");
            break;
        case "3":
            Console.Write("Сума для поповнення: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal d) && d > 0)
                atmService.Deposit(d);
            else
                Console.WriteLine("Невірна сума.");
            break;
        case "4":
            Console.Write("Номер картки отримувача: ");
            var toCard = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Сума переказу: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal t) && t > 0 && !string.IsNullOrEmpty(toCard))
                atmService.Transfer(toCard, t);
            else
                Console.WriteLine("Невірні дані.");
            break;
        case "5":
            atmService.Logout();
            Console.WriteLine("Ви вийшли.\n");
            break;
        default:
            Console.WriteLine("Невірний вибір.");
            break;
    }
    Console.WriteLine();
}
