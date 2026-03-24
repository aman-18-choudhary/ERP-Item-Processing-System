using System.ComponentModel.DataAnnotations;

namespace ItemProcessingSystem.ViewModels
{
    /// <summary>
    /// ViewModel for creating or editing an Item.
    /// 
    /// Separates the UI concern from the database entity.
    /// Notice: ParentName and ChildCount are display-only fields
    /// that don't exist in the database — they enrich the UI.
    /// </summary>
    public class ItemViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Item name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        [Display(Name = "Item Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Weight is required")]
        [Range(0.01, 99999.99, ErrorMessage = "Weight must be between 0.01 and 99999.99")]
        [Display(Name = "Weight (kg)")]
        public decimal Weight { get; set; }

        public int? ParentId { get; set; }

        // ─── Display-only properties (not in the database) ──────────
        [Display(Name = "Parent Item")]
        public string ParentName { get; set; }

        public bool IsProcessed { get; set; }

        [Display(Name = "Created")]
        public System.DateTime CreatedAt { get; set; }

        [Display(Name = "Children")]
        public int ChildCount { get; set; }
    }
}
