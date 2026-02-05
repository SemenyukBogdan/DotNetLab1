using AtmLibrary;

namespace AtmWinApp;

public class MainForm : Form
{
    private AtmService _atmService = null!;
    private readonly TextBox _txtCard;
    private readonly TextBox _txtPin;
    private readonly Panel _panelLogin;
    private readonly Panel _panelMenu;
    private readonly Label _lblBalance;
    private readonly TextBox _txtAmount;
    private readonly TextBox _txtTransferCard;

    public MainForm()
    {
        InitializeData();
        Text = "Банкомат";
        Size = new Size(420, 380);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        StartPosition = FormStartPosition.CenterScreen;

        _panelLogin = new Panel { Dock = DockStyle.Fill };
        _panelMenu = new Panel { Dock = DockStyle.Fill, Visible = false };

        var lblCard = new Label { Text = "Номер картки:", Location = new Point(20, 30), AutoSize = true };
        _txtCard = new TextBox { Location = new Point(20, 55), Size = new Size(360, 23), MaxLength = 16 };
        var lblPin = new Label { Text = "ПІН-код:", Location = new Point(20, 90), AutoSize = true };
        _txtPin = new TextBox { Location = new Point(20, 115), Size = new Size(120, 23), UseSystemPasswordChar = true, MaxLength = 4 };
        var btnLogin = new Button { Text = "Увійти", Location = new Point(20, 160), Size = new Size(100, 30) };
        btnLogin.Click += BtnLogin_Click;

        _panelLogin.Controls.AddRange(new Control[] { lblCard, _txtCard, lblPin, _txtPin, btnLogin });

        _lblBalance = new Label { Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        var btnBalance = new Button { Text = "Переглянути баланс", Location = new Point(20, 55), Size = new Size(180, 28) };
        btnBalance.Click += BtnBalance_Click;
        var btnWithdraw = new Button { Text = "Зняти готівку", Location = new Point(20, 95), Size = new Size(180, 28) };
        btnWithdraw.Click += BtnWithdraw_Click;
        var lblAmount = new Label { Text = "Сума:", Location = new Point(20, 135), AutoSize = true };
        _txtAmount = new TextBox { Location = new Point(70, 132), Size = new Size(130, 23) };
        var btnDeposit = new Button { Text = "Поповнити рахунок", Location = new Point(20, 170), Size = new Size(180, 28) };
        btnDeposit.Click += BtnDeposit_Click;
        var lblToCard = new Label { Text = "На картку:", Location = new Point(20, 210), AutoSize = true };
        _txtTransferCard = new TextBox { Location = new Point(90, 207), Size = new Size(110, 23), MaxLength = 16 };
        var btnTransfer = new Button { Text = "Переказати", Location = new Point(20, 245), Size = new Size(180, 28) };
        btnTransfer.Click += BtnTransfer_Click;
        var btnLogout = new Button { Text = "Вийти", Location = new Point(260, 20), Size = new Size(100, 28) };
        btnLogout.Click += BtnLogout_Click;

        _panelMenu.Controls.AddRange(new Control[]
        {
            _lblBalance, btnBalance, btnWithdraw, lblAmount, _txtAmount, btnDeposit, lblToCard, _txtTransferCard, btnTransfer, btnLogout
        });

        Controls.Add(_panelLogin);
        Controls.Add(_panelMenu);
    }

    private void InitializeData()
    {
        var bank = new Bank("ПриватБанк");
        var atm = new AutomatedTellerMachine("ATM-001", "вул. Хрещатик 1", 100000);
        bank.Atms.Add(atm);
        atm.Bank = bank;
        bank.Accounts.Add(new Account("4111111111111111", "1234", "Іваненко", "Петро", 5000));
        bank.Accounts.Add(new Account("4222222222222222", "5678", "Петренко", "Марія", 12000));
        _atmService = new AtmService(bank, atm);
        _atmService.OnAuthentication += (s, e) =>
            MessageBox.Show(e.Success ? "Вхід виконано успішно." : "Невірний номер картки або ПІН-код.", "Аутентифікація");
        _atmService.OnBalanceViewed += (s, e) =>
            MessageBox.Show($"Баланс на картці {e.CardNumber}: {e.Balance:N2} грн.", "Баланс");
        _atmService.OnWithdraw += (s, e) =>
            MessageBox.Show(e.Success ? $"Знято {e.Amount:N2} грн." : "Помилка зняття коштів.", "Зняття");
        _atmService.OnTransfer += (s, e) =>
            MessageBox.Show(e.Success ? $"Переказ {e.Amount:N2} грн. на картку {e.ToCard} виконано." : "Помилка переказу.", "Переказ");
        _atmService.OnDeposit += (s, e) =>
            MessageBox.Show(e.Success ? $"На рахунок зараховано {e.Amount:N2} грн." : "Помилка поповнення.", "Поповнення");
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string card = _txtCard.Text.Trim();
        string pin = _txtPin.Text;
        if (string.IsNullOrEmpty(card) || string.IsNullOrEmpty(pin))
        {
            MessageBox.Show("Введіть номер картки та ПІН-код.");
            return;
        }
        if (_atmService.Authenticate(card, pin))
        {
            _panelLogin.Visible = false;
            _panelMenu.Visible = true;
            UpdateBalanceLabel();
        }
    }

    private void UpdateBalanceLabel()
    {
        var bal = _atmService.CurrentAccount?.Balance;
        _lblBalance.Text = bal.HasValue ? $"Баланс: {bal.Value:N2} грн." : "Баланс: —";
    }

    private void BtnBalance_Click(object? sender, EventArgs e)
    {
        _atmService.GetBalance();
    }

    private void BtnWithdraw_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(_txtAmount.Text, out decimal amount) || amount <= 0)
        {
            MessageBox.Show("Введіть коректну суму для зняття.");
            return;
        }
        _atmService.Withdraw(amount);
        UpdateBalanceLabel();
    }

    private void BtnDeposit_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(_txtAmount.Text, out decimal amount) || amount <= 0)
        {
            MessageBox.Show("Введіть коректну суму для поповнення.");
            return;
        }
        _atmService.Deposit(amount);
        UpdateBalanceLabel();
    }

    private void BtnTransfer_Click(object? sender, EventArgs e)
    {
        string toCard = _txtTransferCard.Text.Trim();
        if (string.IsNullOrEmpty(toCard))
        {
            MessageBox.Show("Введіть номер картки отримувача.");
            return;
        }
        if (!decimal.TryParse(_txtAmount.Text, out decimal amount) || amount <= 0)
        {
            MessageBox.Show("Введіть коректну суму для переказу.");
            return;
        }
        _atmService.Transfer(toCard, amount);
        UpdateBalanceLabel();
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        _atmService.Logout();
        _txtCard.Clear();
        _txtPin.Clear();
        _txtAmount.Clear();
        _txtTransferCard.Clear();
        _panelMenu.Visible = false;
        _panelLogin.Visible = true;
    }
}
