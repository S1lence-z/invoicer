using Application.DTOs;

namespace Application.Extensions
{
	public static class BankAccountDtoExtensions
	{
		public static bool IsEmpty(this BankAccountDto bankAccount)
		{
			return string.IsNullOrWhiteSpace(bankAccount.AccountNumber)
				&& string.IsNullOrWhiteSpace(bankAccount.BankCode)
				&& string.IsNullOrWhiteSpace(bankAccount.BankName)
				&& string.IsNullOrWhiteSpace(bankAccount.IBAN);
		}
	}
}
