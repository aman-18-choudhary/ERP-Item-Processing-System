using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ItemProcessingSystem.Models
{
    /// <summary>
    /// Represents an item in the ERP system.
    /// Maps to the Items table with a SELF-REFERENCING foreign key on ParentId.
    /// 
    /// WHY self-referencing?
    /// One item can generate multiple child items (processing/splitting).
    /// A child can be processed further to create grandchildren.
    /// This creates a TREE structure using the "Adjacency List" pattern.
    /// 
    /// Example hierarchy:
    ///   Steel Bar (100kg)
    ///   ├── Bolt (30kg)
    ///   ├── Plate (40kg)
    ///   │   ├── Small Plate (20kg)
    ///   │   └── Tiny Plate (15kg)
    ///   └── Scrap (20kg)
    /// </summary>
    public class Item
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Item name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Weight is required")]
        [Range(0.01, 99999.99, ErrorMessage = "Weight must be between 0.01 and 99999.99")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Weight { get; set; }

        /// <summary>
        /// Nullable because ROOT items have no parent.
        /// Only child items have a ParentId pointing to their parent item.
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Indicates whether this item has been processed (split into children).
        /// Once processed, the item cannot be edited but can be viewed in the tree.
        /// </summary>
        public bool IsProcessed { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ─── Navigation Properties ───────────────────────────────────
        // WHY 'virtual'? Entity Framework uses it for lazy loading.
        // Without 'virtual', EF cannot create proxy classes and 
        // navigation properties will be null unless explicitly included.

        /// <summary>
        /// Navigation to the parent item. Null for root items.
        /// </summary>
        [ForeignKey("ParentId")]
        public virtual Item Parent { get; set; }

        /// <summary>
        /// Navigation to all direct children of this item.
        /// Used in tree view and weight validation.
        /// </summary>
        public virtual ICollection<Item> Children { get; set; } = new List<Item>();
    }
}
