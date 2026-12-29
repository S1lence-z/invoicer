using System.Text.Json.Serialization;

namespace Shared.Enums
{
	/// <summary>
	/// Errors a user can cause. The frontend translates each one under the same name in Resources/Localization/ErrorMessages*.resx.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ErrorCode
	{
		SameSupplierAndCustomer,
		InvoiceNumberTaken,
		InvoiceNumberInvalid,
		ContactHasInvoices,
		DefaultSchemeRequired,
		DefaultSchemeNotDeletable,
		SchemeUsedByContact,
		SchemeUsedByInvoice
	}
}
