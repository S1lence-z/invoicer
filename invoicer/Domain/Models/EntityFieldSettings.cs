namespace Domain.Models
{
	/// <summary>
	/// Which entity form fields must be filled in. There is exactly one row for clients and one for own entities.
	/// </summary>
	public record class EntityFieldSettings
	{
		public int Id { get; set; }
		public bool IsClient { get; set; }
		public bool EmailRequired { get; set; }
		public bool PhoneRequired { get; set; }
		public bool BankAccountRequired { get; set; }
		public bool DicRequired { get; set; }

		public static EntityFieldSettings[] CreateDefaults() =>
		[
			new() { Id = 1, IsClient = true },
			// DIC stays optional: entities that are not VAT payers have none
			new() { Id = 2, IsClient = false, EmailRequired = true, PhoneRequired = true, BankAccountRequired = true }
		];
	}
}
