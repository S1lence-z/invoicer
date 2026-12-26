using System.ComponentModel.DataAnnotations;

namespace Frontend.Validators
{
	/// <summary>
	/// <see cref="EmailAddressAttribute"/> rejects an empty string, which is what a blank input binds to.
	/// </summary>
	public class EmailOrEmptyAttribute : ValidationAttribute
	{
		private static readonly EmailAddressAttribute EmailAddress = new();

		public override bool IsValid(object? value)
		{
			return value is string text && string.IsNullOrWhiteSpace(text) || EmailAddress.IsValid(value);
		}
	}
}
