using Domain.Enums;

namespace Application.DTOs.User.Request;

public class ChangeRoleRequest
{
    public UserRole Role { get; set; }
}