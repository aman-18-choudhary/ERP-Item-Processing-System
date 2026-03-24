using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ItemProcessingSystem.ViewModels
{
    /// <summary>
    /// ViewModel for the "Process Item" feature.
    /// 
    /// This is the CORE feature of the project — splitting a parent item
    /// into multiple child items while validating that the total child 
    /// weight does not exceed the parent's weight.
    /// 
    /// WHY a separate ViewModel?
    /// The Process form is complex: it shows parent info (read-only),
    /// remaining weight capacity, AND a dynamic list of child inputs.
    /// No single entity model can represent this UI shape.
    /// </summary>
    public class ProcessItemViewModel
    {
        public int ParentId { get; set; }

        [Display(Name = "Parent Item")]
        public string ParentName { get; set; }

        [Display(Name = "Parent Weight (kg)")]
        public decimal ParentWeight { get; set; }

        [Display(Name = "Remaining Capacity (kg)")]
        public decimal RemainingWeight { get; set; }

        /// <summary>
        /// Dynamic list of children to add.
        /// The user can add/remove rows via JavaScript.
        /// 
        /// MVC Model Binding requires these to be indexed:
        ///   Children[0].Name, Children[0].Weight
        ///   Children[1].Name, Children[1].Weight
        /// The indices MUST be sequential (0, 1, 2...) for binding to work!
        /// </summary>
        public List<ChildItemViewModel> Children { get; set; }
            = new List<ChildItemViewModel>();
    }

    /// <summary>
    /// Represents a single child item being added during processing.
    /// </summary>
    public class ChildItemViewModel
    {
        [Required(ErrorMessage = "Child name is required")]
        [StringLength(200)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Weight is required")]
        [Range(0.01, 99999.99, ErrorMessage = "Weight must be positive")]
        [Display(Name = "Weight (kg)")]
        public decimal Weight { get; set; }
    }
}
