using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("comment")]
    public class Comment
    {
        [Key]
        [Column("idcomment")]
        public int IdComment { get; set; }

        [Column("message")]
        public string Message { get; set; } = string.Empty;

        [Column("id_master")]
        public int IdMaster { get; set; }

        [Column("id_request")]
        public int IdRequest { get; set; }

        // Навигация
        [ForeignKey("IdMaster")]
        public virtual User? Master { get; set; }

        [ForeignKey("IdRequest")]
        public virtual Reguest? Reguest { get; set; }
    }
}
