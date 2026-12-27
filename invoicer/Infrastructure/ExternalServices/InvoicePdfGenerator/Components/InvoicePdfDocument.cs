using Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Shared.Extensions;
using Shared.Enums;

namespace Infrastructure.ExternalServices.InvoicePdfGenerator.Components
{
	public class InvoicePdfDocument(Invoice invoiceModel, string languageTag) : ComponentBase, IDocument
	{
		private readonly string languageTag = languageTag;

		public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
		public DocumentSettings GetSettings() => DocumentSettings.Default;

		public void Compose(IDocumentContainer container)
		{
			container.Page(page =>
			{
				page.Margin(50);
				page.Header().Element(ComposeHeader);
				page.Content().Element(ComposeContent);
				page.Footer().Element(ComposeFooter);
			});
		}

		private void ComposeHeader(IContainer container)
		{
			string headerText = GetText("Title", languageTag);
			container.Row(row =>
			{
				row.RelativeItem().Text(headerText).AlignCenter().FontSize(20).Bold().FontColor(Colors.Black);
			});
		}

		private void ComposeContent(IContainer container)
		{
			Currency invoiceCurrency = invoiceModel.Currency;
			container.Column(col =>
			{
				// Invoice Data
				col.Item().PaddingBottom(20).Row(row =>
				{
					row.RelativeItem().Column(col =>
					{
						col.Spacing(5);
						col.Item().Text(text =>
						{
							text.Span(GetText("IssueDateLabel", languageTag) + " ");
							text.Span(invoiceModel.IssueDate.FormatByCurrencyLocale(invoiceCurrency)).Bold();
						});

						col.Item().Text(text =>
						{
							text.Span(GetText("DueDateLabel", languageTag) + " ");
							text.Span(invoiceModel.DueDate.FormatByCurrencyLocale(invoiceCurrency)).Bold();
						});

						col.Item().Text(text =>
						{
							text.Span(GetText("VatDateLabel", languageTag) + " ");
							text.Span(invoiceModel.VatDate.FormatByCurrencyLocale(invoiceCurrency)).Bold();
						});
					});

					row.RelativeItem().AlignRight().Column(col =>
					{
						col.Spacing(5);
						col.Item().Text(text =>
						{
							text.Span(GetText("InvoiceNumberLabel", languageTag) + " ");
							text.Span(invoiceModel.InvoiceNumber).Bold();
						});

						col.Item().Text(text =>
						{
							text.Span(GetText("VariableSymbolLabel", languageTag) + " ");
							text.Span(invoiceModel.InvoiceNumber).Bold();
						});

						if (invoiceModel.PaymentMethod is { } paymentMethod)
						{
							col.Item().Text(text =>
							{
								text.Span(GetText("PaymentMethodLabel", languageTag) + " ");
								text.Span(GetEnumText(paymentMethod, languageTag)).Bold();
							});
						}

						if (invoiceModel.DeliveryMethod is { } deliveryMethod)
						{
							col.Item().Text(text =>
							{
								text.Span(GetText("DeliveryMethodLabel", languageTag) + " ");
								text.Span(GetEnumText(deliveryMethod, languageTag)).Bold();
							});
						}
					});
				});

				// Entities Data
				col.Item().PaddingBottom(20).Border(1).Padding(10).Row(row =>
				{
					row.RelativeItem().Column(innerCol =>
					{
						innerCol.Spacing(5);
						innerCol.Item().Text(GetText("SellerSectionTitle", languageTag)).FontSize(14);
						innerCol.Item().Component(new EntityComponent(invoiceModel.Seller!, languageTag));
					});

					row.RelativeItem().Column(innerCol =>
					{
						innerCol.Spacing(5);
						innerCol.Item().Text(GetText("BuyerSectionTitle", languageTag)).FontSize(14);
						innerCol.Item().Component(new EntityComponent(invoiceModel.Buyer!, languageTag));
					});
				});

				// Invoice Items Data
				col.Item().Component(new InvoiceItemsComponent(invoiceModel.Items, invoiceModel.Currency, languageTag, invoiceModel.Seller!.RegistrationText));
			});
		}

		private void ComposeFooter(IContainer container)
		{
			const float signatureWidth = 200;
			container.Row(row =>
			{
				// Empty item of the same width as the signature block keeps the page number centered
				row.ConstantItem(signatureWidth);
				row.RelativeItem().AlignBottom().AlignCenter().Text(x => x.CurrentPageNumber());
				// Bottom right of the last page
				row.ConstantItem(signatureWidth).Dynamic(new SignatureBlockComponent(invoiceModel.SignedBy, languageTag));
			});
		}
	}
}
