using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMaps.Data.Entitats;

public class LlocPublic
{
    [Key]
    public int LlocID { get; set; }

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Nom { get; set; } = "";

    [Required]
    [StringLength(200)]
    public string Adreca { get; set; } = "";

    public TipusLloc Tipus { get; set; }

    public bool EsGratuit { get; set; }

    [Range(0, 99.99)]
    public decimal Preu { get; set; }

    public bool Accessible { get; set; }

    public bool TeCanviador { get; set; }

    public bool Unisex { get; set; }

    [StringLength(50)]
    public string? Horari { get; set; }

    public Estat Estat { get; set; } = Estat.ACTIU;

    public DateTime DataAlta { get; set; }

    public int ZonaId { get; set; }

    public int IdCreador { get; set; }

    public double Latitud { get; set; }

    public double Longitud { get; set; }

    public virtual Zona Zona { get; set; } = null!;

    [ForeignKey(nameof(IdCreador))]
    public virtual Usuari Creador { get; set; } = null!;

    public virtual ICollection<Ressenya> Ressenyes { get; set; } = new List<Ressenya>();
}