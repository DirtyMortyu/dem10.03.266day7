using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("user")]
    public class User
    {
        [Key]
        [Column("iduser")]
        public int IdUser { get; set; }

        [Column("fio")]
        public string Fio { get; set; } = string.Empty;

        [Column("phone")]
        public long Phone { get; set; }

        [Column("login")]
        public string Login { get; set; } = string.Empty;

        [Column("password")]
        public string Password { get; set; } = string.Empty;

        [Column("id_type")]
        public int IdType { get; set; }

        // Навигация
        [ForeignKey("IdType")]
        public virtual Role? Role { get; set; }

        [InverseProperty("Master")]
        public virtual ICollection<Reguest> MasterReguests { get; set; } = new List<Reguest>();

        [InverseProperty("Client")]
        public virtual ICollection<Reguest> ClientReguests { get; set; } = new List<Reguest>();

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public override string ToString() => Fio;
    }
}
