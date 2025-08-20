using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Model
{
    public class Register
    {
        [Key]
        public int Id { get; set; } //primarykey

        [Required]
        public string Name { get; set; } = null!; //Name

        public string Email { get; set; }  //Email

        public string mobile { get; set; }  //MobileNumber

        public string password { get; set; }  //Password


    }
}
