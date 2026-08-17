using Microsoft.VisualBasic;
using myShop.DAL.Models;
using myShop.DAL.Repositories.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace myshop.Entities.Models
{
    public class Category : BaseEntity<int>, IAuditable
    {
        

    
        public string Name { get; set; }

        public string Description { get; set; }

        // SOFT delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
