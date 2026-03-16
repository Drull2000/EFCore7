using EFCore7.Entities;
using System;
using System.ComponentModel.DataAnnotations;

namespace EFCore7.Entities
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; }

        [Range(1, int.MaxValue)]
        public int Year { get; set; }

        public string Description { get; set; }

        public DateTime AddedDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}