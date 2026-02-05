using AtmLibrary;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace AtmWinApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
       
        var bank = new Bank("ПриватБанк");
        bank.Accounts.Add(new Account("4111111111111111", "1234", "Іваненко", "Петро", 5000));
        bank.Accounts.Add(new Account("4222222222222222", "5678", "Петренко", "Марія", 12000));
    }
}
