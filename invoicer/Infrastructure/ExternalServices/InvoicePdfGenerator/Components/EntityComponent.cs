using Backend.Utils.InvoicePdfGenerator;
using Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Infrastructure.ExternalServices.InvoicePdfGenerator.Components
{
	public class EntityComponent(Entity entityModel, string languageTag) : ComponentBase, IComponent
	{
		public void Compose(IContainer container)
		{
			container.Column(col =>
			{
				col.Item().Text($"{entityModel.Name}").Bold();
				col.Item().Component(new AddressComponent(entityModel.Address!));
				col.Item().Text(Environment.NewLine);
				if (entityModel.BankAccount is not null && !BankAccountComponent.IsEmpty(entityModel.BankAccount))
				{
					col.Item().Component(new BankAccountComponent(entityModel.BankAccount, languageTag));
					col.Item().Text(Environment.NewLine);
				}

				col.Item().Text($"{GetLocalizedText("ICO:", "IČO:", languageTag)} {entityModel.Ico}");
				if (!string.IsNullOrWhiteSpace(entityModel.Dic))
					col.Item().Text($"{GetLocalizedText("VAT ID:", "DIČ:", languageTag)} {entityModel.Dic}");
				if (!string.IsNullOrWhiteSpace(entityModel.Email))
					col.Item().Text($"{GetLocalizedText("Email:", "Email:", languageTag)} {entityModel.Email}");
				if (!string.IsNullOrWhiteSpace(entityModel.PhoneNumber))
					col.Item().Text($"{GetLocalizedText("Phone:", "Telefon:", languageTag)}  {entityModel.PhoneNumber}");
			});
		}
	}
}
