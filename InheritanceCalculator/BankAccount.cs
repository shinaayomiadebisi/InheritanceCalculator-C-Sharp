namespace Inheritance
{
  public class BankAccount
  {
    float balance;

    public float Balance //This is called property
    {
      get { return balance; }
    } 
    public BankAccount(float initialBalance)
    {
      this.balance = initialBalance;
    }

    public void Deposit(float amount)
    {
      balance += amount;
    }
    public void Withdraw(float amount)
    {
      if(amount > balance)
        Console.WriteLine("The balance is less than requested amount!!");
      else
        balance -= amount;
    }
  }
}