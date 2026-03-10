using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("reguest")]
    public class Reguest
    {
        [Key]
        [Column("idreguest")]
        public int IdReguest { get; set; }

        [Column("startDate")]
        public DateTime StartDate { get; set; }

        [Column("id_orgTechType")]
        public int IdOrgTechType { get; set; }

        [Column("Model")]
        public string Model { get; set; } = string.Empty;

        [Column("id_problemDescryption")]
        public int IdProblemDescryption { get; set; }

        [Column("id_Status")]
        public int IdStatus { get; set; }

        [Column("completionDate")]
        public DateTime? CompletionDate { get; set; }

        [Column("repairParts")]
        public string? RepairParts { get; set; }

        [Column("id_master")]
        public int? IdMaster { get; set; }

        [Column("id_client")]
        public int IdClient { get; set; }

        // Навигация
        [ForeignKey("IdOrgTechType")]
        public virtual OrgTechType? OrgTechType { get; set; }

        [ForeignKey("IdProblemDescryption")]
        public virtual ProblemDescryption? ProblemDescryption { get; set; }

        [ForeignKey("IdStatus")]
        public virtual Status? Status { get; set; }

        [ForeignKey("IdMaster")]
        public virtual User? Master { get; set; }

        [ForeignKey("IdClient")]
        public virtual User? Client { get; set; }

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
