using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Usuari
{
    [Key]
    public int UsuariID { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string NomUsuari { get; set; } = "";

    [Required]
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; } = "";

    public DateTime DataRegistre { get; set; }

    public int Karma { get; set; } = 0;

    public virtual ICollection<LlocPublic> LlocsCreats { get; set; } = new List<LlocPublic>();

    public virtual ICollection<Ressenya> Ressenyes { get; set; } = new List<Ressenya>();
}