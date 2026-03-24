using System.Collections.Generic;
using ItemProcessingSystem.Models;
using ItemProcessingSystem.ViewModels;

namespace ItemProcessingSystem.Services
{
    /// <summary>
    /// Interface for all Item-related business operations.
    /// 
    /// Notice how each method maps to a specific business capability:
    ///   - CRUD operations (Get, Create, Update, Delete)
    ///   - Search/filtering (GetAllItems with searchTerm)
    ///   - Business processes (ProcessItem, GetRemainingWeight)
    ///   - Hierarchy queries (GetRootItems, GetItemTree)
    /// </summary>
    public interface IItemService
    {
        // ─── CRUD Operations ─────────────────────────────────────────

        /// <summary>
        /// Gets all items, optionally filtered by search term.
        /// </summary>
        IEnumerable<Item> GetAllItems(string searchTerm = null);

        /// <summary>
        /// Gets a single item by ID, including its Parent and Children.
        /// </summary>
        Item GetItemById(int id);

        /// <summary>
        /// Creates a new item (root or child).
        /// </summary>
        void CreateItem(Item item);

        /// <summary>
        /// Updates an existing item's Name and Weight.
        /// </summary>
        void UpdateItem(Item item);

        /// <summary>
        /// Deletes an item. Throws if the item has children.
        /// </summary>
        void DeleteItem(int id);

        // ─── Hierarchy Queries ───────────────────────────────────────

        /// <summary>
        /// Gets only root items (where ParentId == null).
        /// </summary>
        IEnumerable<Item> GetRootItems();

        /// <summary>
        /// Gets the complete item tree for the Tree View.
        /// Loads all items in a single query to avoid N+1 problem.
        /// </summary>
        IEnumerable<Item> GetItemTree();

        // ─── Processing Logic ────────────────────────────────────────

        /// <summary>
        /// Processes a parent item by adding child items.
        /// Validates that total child weight doesn't exceed parent weight.
        /// Marks the parent as processed.
        /// </summary>
        void ProcessItem(int parentId, List<ChildItemViewModel> children);

        /// <summary>
        /// Calculates the remaining weight capacity for a parent item.
        /// RemainingWeight = Parent.Weight - Sum(Children.Weight)
        /// </summary>
        decimal GetRemainingWeight(int parentId);
    }
}
