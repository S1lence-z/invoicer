using Shared.Enums;

namespace Domain.Utils
{
	/// <summary>
	/// An error caused by the user's input. <paramref name="args"/> fill the placeholders of the translated message.
	/// </summary>
	public class UserErrorException(ErrorCode code, string message, params string[] args) : ArgumentException(message)
	{
		public ErrorCode Code { get; } = code;
		public string[] Args { get; } = args;
	}
}
