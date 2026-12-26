using System.ComponentModel.DataAnnotations;

namespace Frontend.Validators
{
	/// <summary>
	/// <see cref="RequiredAttribute"/> that only applies while the named bool property of the model is true.
	/// </summary>
	public class RequiredWhenAttribute(string conditionProperty) : RequiredAttribute
	{
		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			var property = validationContext.ObjectType.GetProperty(conditionProperty)
				?? throw new InvalidOperationException($"{validationContext.ObjectType.Name} has no property {conditionProperty}");

			return property.GetValue(validationContext.ObjectInstance) is true
				? base.IsValid(value, validationContext)
				: ValidationResult.Success;
		}
	}
}
