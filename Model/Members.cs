using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Model
{
    public class Members
    {
        [Key]
        public int Id { get; set; } //primarykey

        [Required]
        public string Name { get; set; } = null!; //Name

        public string Age { get; set; }  //Age

        public string Country { get; set; }  //Country

        public string Role { get; set; }
    }
}
