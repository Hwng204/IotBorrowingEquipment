namespace IotBorrowing_PRN232.Core.Application.Dtos
{
	public class AuthResponseDto
	{
		public string Token { get; set; } = null!;
		public string Email { get; set; } = null!;
		public string FullName { get; set; } = null!;
		public string Role { get; set; } = null!;
		public string CodeIdentify { get; set; } = null!;
	}
}