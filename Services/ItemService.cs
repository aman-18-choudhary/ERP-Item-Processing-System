using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using ItemProcessingSystem.Models;
using ItemProcessingSystem.ViewModels;

namespace ItemProcessingSystem.Services
{
    /// <summary>
    /// Implements all Item business logic.
    /// This is where the CORE LOGIC of your project lives.
    /// 
    /// KEY PRINCIPLE: Controllers call these methods.
    /// Controllers never access DbContext directly.
    /// All validation and business rules are HERE.
    /// </summary>
    public class ItemService : IItemService
    {
        private readonly AppDbContext _context;

        public ItemService(AppDbContext context)
        {
            _context = context;
        }

        // ═════════════════════════════════════════════════════════════
        // CRUD OPERATIONS
        // ═════════════════════════════════════════════════════════════

        public IEnumerable<Item> GetAllItems(string searchTerm = null)
        {
            // Start with IQueryable — the query is NOT executed yet.
            // It builds up a SQL query that only runs when you call ToList().
            // This is called "deferred execution" — important concept!
            var query = _context.Items
                .Include(i => i.Parent)     // Eager load parent for display
                .Include(i => i.Children)   // Eager load children for ChildCount
                .AsQueryable();

            // Apply search filter BEFORE executing the query
            // This translates to: WHERE Name LIKE '%searchTerm%' in SQL
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(i => i.Name.Contains(searchTerm));
            }

            return query.OrderByDescending(i => i.CreatedAt).ToList();
        }

        public Item GetItemById(int id)
        {
            // Include() = Eager Loading
            // Without it, item.Children and item.Parent would be null
            // (unless you're relying on lazy loading, which is unreliable)
            return _context.Items
                .Include(i => i.Children)
                .Include(i => i.Parent)
                .FirstOrDefault(i => i.Id == id);
        }

        public void CreateItem(Item item)
        {
            item.CreatedAt = DateTime.Now;
            item.IsProcessed = false;

            // If ParentId is provided, validate the parent exists
            if (item.ParentId.HasValue)
            {
                var parent = _context.Items.Find(item.ParentId.Value);
                if (parent == null)
                    throw new ArgumentException("The specified parent item does not exist.");
            }

            _context.Items.Add(item);
            _context.SaveChanges();
        }

        public void UpdateItem(Item item)
        {
            var existing = _context.Items.Find(item.Id);
            if (existing == null)
                throw new ArgumentException("Item not found.");

            // DESIGN DECISION: Don't allow editing processed items
            // WHY? Once an item is split into children, changing its weight
            // could invalidate the parent-child weight constraint.
            if (existing.IsProcessed)
                throw new InvalidOperationException(
                    "Cannot edit a processed item. Its weight is already distributed to children.");

            existing.Name = item.Name;
            existing.Weight = item.Weight;
            // NOTE: We intentionally do NOT allow changing ParentId via edit.
            // Reparenting an item would break the weight hierarchy.

            _context.SaveChanges();
        }

        public void DeleteItem(int id)
        {
            var item = _context.Items
                .Include(i => i.Children)
                .FirstOrDefault(i => i.Id == id);

            if (item == null)
                throw new ArgumentException("Item not found.");

            // DESIGN DECISION: Prevent deletion of items with children
            // 
            // Three options exist:
            //   Option A: Cascade delete (delete children too) → dangerous!
            //   Option B: Orphan children (set ParentId = null) → breaks hierarchy
            //   Option C: Prevent deletion → safest, user must remove children first
            //
            // We choose Option C: SAFETY FIRST
            // Be ready to discuss trade-offs in your interview!

            if (item.Children != null && item.Children.Any())
            {
                throw new InvalidOperationException(
                    "Cannot delete this item because it has child items. " +
                    "Please delete all child items first.");
            }

            _context.Items.Remove(item);
            _context.SaveChanges();
        }

        // ═════════════════════════════════════════════════════════════
        // HIERARCHY QUERIES
        // ═════════════════════════════════════════════════════════════

        public IEnumerable<Item> GetRootItems()
        {
            return _context.Items
                .Where(i => i.ParentId == null)
                .OrderBy(i => i.Name)
                .ToList();
        }

        public IEnumerable<Item> GetItemTree()
        {
            // ─── THE N+1 PROBLEM AND OUR SOLUTION ────────────────────
            //
            // BAD approach (N+1):
            //   Load root items → for each root, load children → for each child,
            //   load grandchildren → ... Each level = new DB query!
            //   100 items across 5 levels = potentially 100 queries!
            //
            // GOOD approach (what we do):
            //   Load ALL items in ONE query into memory.
            //   Entity Framework automatically wires up the Parent/Children
            //   navigation properties because all items share the same DbContext.
            //   Then we just filter for root items — the tree is already built!
            //
            // Result: 1 query instead of N. Massive performance win.
            // INTERVIEW GOLD: Explain the N+1 problem and this solution.

            var allItems = _context.Items.ToList();

            // Return only roots — their Children collections are already populated
            return allItems.Where(i => i.ParentId == null).ToList();
        }

        // ═════════════════════════════════════════════════════════════
        // PROCESSING LOGIC (THE STAR FEATURE)
        // ═════════════════════════════════════════════════════════════

        public decimal GetRemainingWeight(int parentId)
        {
            var parent = _context.Items
                .Include(i => i.Children)
                .FirstOrDefault(i => i.Id == parentId);

            if (parent == null)
                throw new ArgumentException("Parent item not found.");

            decimal usedWeight = parent.Children.Sum(c => c.Weight);
            return parent.Weight - usedWeight;
        }

        public void ProcessItem(int parentId, List<ChildItemViewModel> children)
        {
            // ─── STEP 1: Validate parent exists ─────────────────────
            var parent = _context.Items
                .Include(i => i.Children)
                .FirstOrDefault(i => i.Id == parentId);

            if (parent == null)
                throw new ArgumentException("Parent item not found.");

            // ─── STEP 2: Validate children list is not empty ────────
            if (children == null || !children.Any())
                throw new InvalidOperationException("At least one child item is required.");

            // ─── STEP 3: Calculate weights ──────────────────────────
            decimal newChildWeight = children.Sum(c => c.Weight);
            decimal existingChildWeight = parent.Children.Sum(c => c.Weight);
            decimal totalChildWeight = existingChildWeight + newChildWeight;

            // ─── STEP 4: THE KEY VALIDATION ─────────────────────────
            // Total weight of ALL children (existing + new) must not 
            // exceed the parent's weight.
            //
            // COMMON BUG: Forgetting to include existing children!
            // If parent was partially processed before, the old children
            // must be counted too.

            if (totalChildWeight > parent.Weight)
            {
                decimal remaining = parent.Weight - existingChildWeight;
                throw new InvalidOperationException(
                    $"Weight validation failed! " +
                    $"New children total: {newChildWeight} kg. " +
                    $"Existing children total: {existingChildWeight} kg. " +
                    $"Combined total: {totalChildWeight} kg exceeds " +
                    $"parent weight: {parent.Weight} kg. " +
                    $"Remaining capacity: {remaining} kg.");
            }

            // ─── STEP 5: Create child items ─────────────────────────
            foreach (var child in children)
            {
                var newItem = new Item
                {
                    Name = child.Name,
                    Weight = child.Weight,
                    ParentId = parentId,
                    IsProcessed = false,
                    CreatedAt = DateTime.Now
                };
                _context.Items.Add(newItem);
            }

            // ─── STEP 6: Mark parent as processed ───────────────────
            parent.IsProcessed = true;

            // Save everything in one transaction
            // If any part fails, nothing is saved (atomicity!)
            _context.SaveChanges();
        }
    }
}
