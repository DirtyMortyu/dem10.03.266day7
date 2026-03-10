using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace demm040326.Models
{
    [Table("Role")]
    public class Role
    {
        [Key]
        [Column("idRole")]
        public int IdRole { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<User> Users { get; set; } = new List<User>();

        public override string ToString() => Name;
    }
}
