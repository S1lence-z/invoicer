namespace Application.DTOs
{
	public record class EntityFieldSettingsDto
	{
		public int Id { get; set; }
		public bool IsClient { get; set; }
		public bool EmailRequired { get; set; }
		public bool PhoneRequired { get; set; }
		public bool BankAccountRequired { get; set; }
		public bool DicRequired { get; set; }
	}
}
