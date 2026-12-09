using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class RolPermiso
{
    [Key]
    public long IdRolPermiso { get; set; }
    public long IdRol { get; set; }
    public long IdPermiso { get; set; }
    public DateTime FechaAsignacion { get; set; }
}
