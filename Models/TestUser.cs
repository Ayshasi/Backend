using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestUsers.Models
{
   
    public class TestUser
    {
        
        public int EmpId { get; set; }
        [Required]
        public string Username { get; set; } 
        

        [Required]
        public string PasswordHash { get; set; } 

        public bool IsDeleted { get; set; } = false;
    }
}
