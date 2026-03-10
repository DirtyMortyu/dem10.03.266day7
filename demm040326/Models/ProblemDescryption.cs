using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("problemDescryption")]
    public class ProblemDescryption
    {
        [Key]
        [Column("idproblemDescryption")]
        public int IdProblemDescryption { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Reguest> Reguests { get; set; } = new List<Reguest>();

        public override string ToString() => Name;
    }
}
