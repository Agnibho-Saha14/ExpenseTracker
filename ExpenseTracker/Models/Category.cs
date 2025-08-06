using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ExpenseTracker.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Column(TypeName = "nvarchar(60)")]
        public String Title { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(5)")]
        public String Icon { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(120)")]
        public String Type { get; set; } = string.Empty;

    }
}
