using System.Globalization;
using System.Resources;
using Shared.Extensions;

namespace Infrastructure.ExternalServices.InvoicePdfGenerator
{
	/// <summary>
	/// Texts come from Resources/InvoicePdf*.resx. The culture is always passed explicitly: the PDF language is
	/// chosen per export and is independent of the server's culture. Untranslated languages fall back to English.
	/// </summary>
	public abstract class ComponentBase
	{
		private static readonly ResourceManager Texts = new("Infrastructure.Resources.InvoicePdf", typeof(ComponentBase).Assembly);

		protected static string GetText(string key, string languageTag) => Find(key, languageTag) ?? key;

		protected static string GetEnumText<TEnum>(TEnum value, string languageTag) where TEnum : struct, Enum
		{
			return Find($"{typeof(TEnum).Name}.{value}", languageTag) ?? value.ToString().SeperateCamelCase();
		}

		private static string? Find(string key, string languageTag) => Texts.GetString(key, GetCulture(languageTag));

		private static CultureInfo GetCulture(string languageTag)
		{
			try
			{
				return CultureInfo.GetCultureInfo(languageTag);
			}
			catch (CultureNotFoundException)
			{
				return CultureInfo.InvariantCulture;
			}
		}
	}
}
