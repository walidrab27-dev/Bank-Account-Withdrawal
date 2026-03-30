namespace Bank_Account_Withdrawal
{
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException() : base("You can't withdraw amount greater than your balance")
        {
        }
        public InsufficientBalanceException(string message) : base(message)
        {
        }
        public InsufficientBalanceException(string message, Exception inner) : base(message, inner)
        {
        }
    }
    public class Account
    {
        public string OwnerName { get; set; }
        public decimal Balance { get; set; }
        public decimal Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero");
            }
            if (amount > Balance)
            {
                throw new InsufficientBalanceException($"Balance is {Balance}, cannot withdraw {amount}");
            }
            Balance -= amount;
            return amount;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Account account = new Account { OwnerName = "Walid Rabei", Balance = 10000m };
                account.Withdraw(10001);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}