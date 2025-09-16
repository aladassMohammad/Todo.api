namespace Todo.Application.DTOs.UserDtos
{
    public class ResetPasswordDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? NewPassword { get; set; }
    }
}