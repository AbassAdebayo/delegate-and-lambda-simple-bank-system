namespace DelegateAndLambda;

public delegate void TransactionHandler(string message);
public class BankAccount
{
    public event TransactionHandler OnDeposit;
    public event TransactionHandler OnWithdraw;
    public event TransactionHandler OnBalanceCheck;
    public event TransactionHandler ChargesOnDeposit;
    public event TransactionHandler ChargesOnDebit;
    
    private decimal _balance;
    private decimal _charges;
    private decimal _depositCharges;

    public void Deposit(decimal amount)
    {
        if (amount <= 0 || amount < 100)
        {
            ThrowMessage("Amount must be above 100");
        }
        if (amount >= 10000 && amount < 40000)
        {
            _depositCharges = 50;
            amount -= _depositCharges;
        }
        else if(amount >= 40000)
        {
            _depositCharges = 100;
            amount -= _depositCharges;
        }
        
        _balance += amount;
        OnDeposit.Invoke($"Deposited: #{amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0 || amount < 1000)
        {
            ThrowMessage("Amount must be 1000 or above");
        }

        if (amount > _balance)
        {
            ThrowMessage("Insufficient funds");
        }
        else if (amount >= 10000 && amount < 40000)
        {
            _charges = 50;
            _balance -= _charges;
        }
        else if(amount >= 40000)
        {
            _charges = 100;
            _balance -= _charges;
        }
        _balance -= amount;
        OnWithdraw.Invoke($"Withdrawn: #{amount}");
    }

    public void PrintDepositCharges()
    {
        ChargesOnDeposit.Invoke($"Charges for deposit: #{_depositCharges}");
    }

    public void PrintWithdrawCharges()
    {
        ChargesOnDebit.Invoke($"Charges for withdrawal: #{_charges}");
    }

    public void PrintBalance()
    {
        OnBalanceCheck.Invoke($"Current bal: #{_balance}");
    }

    private string ThrowMessage(string message)
    {
        return message;
    }
}