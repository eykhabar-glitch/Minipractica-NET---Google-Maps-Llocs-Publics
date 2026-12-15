using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CMaps.Data.Entitats;

public class Zona
{
    [Key]
    [JsonPropertyName("id")]
    public int IdZona { get; set; }

    [Required]
    [StringLength(80)]
    public string Nom { get; set; } = "";

    public TipusZona Tipus { get; set; }

    public int? IdZonaPare { get; set; }

    
    [JsonIgnore]
    [ForeignKey(nameof(IdZonaPare))]
    public virtual Zona? ZonaPare { get; set; }

    public virtual ICollection<Zona> Subzones { get; set; } = new List<Zona>();

    [JsonIgnore]
    public virtual ICollection<LlocPublic> Llocs { get; set; } = new List<LlocPublic>();
}