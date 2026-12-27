using Backend.Utils.InvoicePdfGenerator;
using Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Infrastructure.ExternalServices.InvoicePdfGenerator.Components
{
	public class BankAccountComponent(BankAccount bankAccModel, string languageTag) : ComponentBase, IComponent
	{
		public static bool IsEmpty(BankAccount bankAccount)
		{
			return string.IsNullOrWhiteSpace(bankAccount.BankName)
				&& string.IsNullOrWhiteSpace(bankAccount.AccountNumber)
				&& string.IsNullOrWhiteSpace(bankAccount.IBAN);
		}

		public void Compose(IContainer container)
		{
			container.Column(col =>
			{
				if (!string.IsNullOrWhiteSpace(bankAccModel.BankName))
					col.Item().Text(GetLocalizedText("Bank: ", "Banka: ", languageTag) + bankAccModel.BankName);
				if (!string.IsNullOrWhiteSpace(bankAccModel.AccountNumber))
					col.Item().Text(GetLocalizedText("Account/Bank Code: ", "Číslo účtu/Kód banky: ", languageTag) + $"{bankAccModel.AccountNumber}/{bankAccModel.BankCode}");
				if (!string.IsNullOrWhiteSpace(bankAccModel.IBAN))
					col.Item().Text($"IBAN: {bankAccModel.IBAN}");
			});
		}
	}
}
