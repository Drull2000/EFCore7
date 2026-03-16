using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EFCore7.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}