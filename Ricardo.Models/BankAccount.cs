using Ricardo.Technical.Test.Errors;

namespace Ricardo.Models
{
    public class BankAccount
	{
		public decimal Money { get; private set; }

		public BankAccount(decimal money)
		{
			Money = money;
		}

		public bool CanWithdraw(decimal amount)
		{
			return Money >= amount;
		}

		public void Withdraw(decimal amount)
		{
			Money -= amount;
		}

		public static BankAccount Open(decimal money)
		{
			if(money >= 1)
				return new BankAccount(money);
			throw new InsufficientFundsException("Cannot open a bank account with less than £1.");
		}
	}
}
