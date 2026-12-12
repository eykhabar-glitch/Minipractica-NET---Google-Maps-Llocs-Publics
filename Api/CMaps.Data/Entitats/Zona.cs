using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMaps.Data.Entitats;

public class Zona
{
    [Key]
    public int IdZona { get; set; }

    [Required]
    [StringLength(80)]
    public string Nom { get; set; } = "";

    public TipusZona Tipus { get; set; }

    public int? IdZonaPare { get; set; }

    [ForeignKey(nameof(IdZonaPare))]
    public virtual Zona? ZonaPare { get; set; }

    public virtual ICollection<Zona> Subzones { get; set; } = new List<Zona>();

    public virtual ICollection<LlocPublic> Llocs { get; set; } = new List<LlocPublic>();
}