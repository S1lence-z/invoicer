using Application.DTOs.Api;
using Frontend.Localization;

namespace Frontend.Utils
{
	public class ApiException(ApiErrorResponse errorResponse) : Exception(ErrorMessages.Localize(errorResponse))
	{
		public ApiErrorResponse Error { get; } = errorResponse;

		public override string ToString()
		{
			return Error.ToString();
		}
	}
}
