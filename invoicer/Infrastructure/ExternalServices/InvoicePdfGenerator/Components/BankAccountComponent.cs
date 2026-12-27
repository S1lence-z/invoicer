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
					col.Item().Text(GetText("BankNameLabel", languageTag) + " " + bankAccModel.BankName);
				if (!string.IsNullOrWhiteSpace(bankAccModel.AccountNumber))
					col.Item().Text(GetText("AccountNumberLabel", languageTag) + $" {bankAccModel.AccountNumber}/{bankAccModel.BankCode}");
				if (!string.IsNullOrWhiteSpace(bankAccModel.IBAN))
					col.Item().Text(GetText("IbanLabel", languageTag) + $" {bankAccModel.IBAN}");
			});
		}
	}
}
