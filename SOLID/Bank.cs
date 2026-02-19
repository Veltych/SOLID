namespace SOLID_Fundamentals  //LSP
{
    public interface IAccount
    {
        decimal Balance { get; }
        void Deposit(decimal amount);
    }
    public interface IWithdrawableAccount : IAccount
    {
        void Withdraw(decimal amount);
    }
    public interface IInterestBearingAccount : IAccount
    {
        decimal CalculateInterest();
    }
    public class SavingsAccount : IWithdrawableAccount, IInterestBearingAccount
    {
        public decimal Balance { get; private set; }
        private readonly decimal _minimumBalance = 100m;
        public void Deposit(decimal amount) => Balance += amount;
        public void Withdraw(decimal amount)
        {
            if (Balance - amount < _minimumBalance)
                throw new InvalidOperationException("Minimum balance violation");
            Balance -= amount;
        }
        public decimal CalculateInterest() => Balance * 0.01m;
    }
    public class FixedDepositAccount : IAccount, IInterestBearingAccount
    {
        public decimal Balance { get; private set; }
        public DateTime MaturityDate { get; }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }
        public void Deposit(decimal amount) => Balance += amount;
        public decimal CalculateInterest() => Balance * 0.05m;
        public void WithdrawAtMaturity(decimal amount)
        {
            if (DateTime.Now < MaturityDate)
                throw new InvalidOperationException("Too early");
            Balance -= amount;
        }
    }
}
