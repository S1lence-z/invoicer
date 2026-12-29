using Domain.Utils;
using Shared.Enums;

namespace Application.DTOs.Api
{
	public class ApiErrorResponse(string message, string details, int statusCode)
	{
		public string Message { get; set; } = message;
		public string Details { get; set; } = details;
		public int StatusCode { get; set; } = statusCode;
		public ErrorCode? Code { get; set; }
		public string[] Args { get; set; } = [];

		public static ApiErrorResponse Create(string message, string details, int statusCode)
		{
			return new ApiErrorResponse(message, details, statusCode);
		}

		public static ApiErrorResponse Create(Exception exception, int statusCode)
		{
			ApiErrorResponse response = new(exception.Message, exception.Message, statusCode);
			if (exception is UserErrorException userError)
			{
				response.Code = userError.Code;
				response.Args = userError.Args;
			}
			return response;
		}

		public override string ToString()
		{
			return $"API Error: {Message}, Details: {Details}, StatusCode: {StatusCode}";
		}
	}
}
