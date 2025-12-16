using System.ComponentModel.DataAnnotations;
using Trialx.Domain.Enum;

namespace Trialx.Domain.Entities;

public class UserRoleDetails
{
    [Key]
    public int UserRoleDetailsId { get; set; }

    [Display(Name = "Rol")]
    public UserType? UserType { get; set; }

    [Display(Name = "Usuario")]
    public string? UserId { get; set; }

    //Relacion
    public User? User { get; set; }
}