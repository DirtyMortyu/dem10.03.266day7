using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("Status")]
    public class Status
    {
        [Key]
        [Column("idStatus")]
        public int IdStatus { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Reguest> Reguests { get; set; } = new List<Reguest>();

        public override string ToString() => Name;
    }
}
