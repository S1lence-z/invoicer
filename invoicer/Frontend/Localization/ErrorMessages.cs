using System.Resources;
using Application.DTOs.Api;

namespace Frontend.Localization
{
	/// <summary>
	/// Translates API errors through Resources/Localization/ErrorMessages*.resx, keyed by <see cref="Shared.Enums.ErrorCode"/>.
	/// Errors without a code keep the English message from the backend.
	/// </summary>
	public static class ErrorMessages
	{
		private static readonly ResourceManager Resources = new("Frontend.Resources.Localization.ErrorMessages", typeof(ErrorMessages).Assembly);

		public static string Localize(ApiErrorResponse error)
		{
			string? format = error.Code is null ? null : Resources.GetString(error.Code.Value.ToString());
			return format is null ? error.Message : string.Format(format, error.Args);
		}
	}
}
