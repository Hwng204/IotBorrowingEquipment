namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class RegisterDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string CodeIdentify { get; set; } = null!;
    }
}