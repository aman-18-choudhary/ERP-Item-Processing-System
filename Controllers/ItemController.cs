using System;
using System.Linq;
using System.Web.Mvc;
using ItemProcessingSystem.Filters;
using ItemProcessingSystem.Models;
using ItemProcessingSystem.Services;
using ItemProcessingSystem.ViewModels;

namespace ItemProcessingSystem.Controllers
{
    /// <summary>
    /// Handles all Item-related operations: CRUD, Processing, and Tree View.
    /// 
    /// [AuthorizeUser] ensures ALL actions in this controller require login.
    /// Unauthenticated users are automatically redirected to /Account/Login.
    /// </summary>
    [AuthorizeUser]
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;

        public ItemController()
        {
            _itemService = new ItemService(new AppDbContext());
        }

        // ═════════════════════════════════════════════════════════════
        // LIST & SEARCH
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item
        /// Lists all items with optional search filtering.
        /// </summary>
        public ActionResult Index(string search)
        {
            var items = _itemService.GetAllItems(search);

            // Map entities to ViewModels for the View
            var viewModels = items.Select(i => new ItemViewModel
            {
                Id = i.Id,
                Name = i.Name,
                Weight = i.Weight,
                ParentId = i.ParentId,
                ParentName = i.Parent != null ? i.Parent.Name : "(Root Item)",
                IsProcessed = i.IsProcessed,
                CreatedAt = i.CreatedAt,
                ChildCount = i.Children != null ? i.Children.Count : 0
            }).ToList();

            ViewBag.SearchTerm = search;
            return View(viewModels);
        }

        // ═════════════════════════════════════════════════════════════
        // DETAILS
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Details/5
        /// Shows item details including its children.
        /// </summary>
        public ActionResult Details(int id)
        {
            var item = _itemService.GetItemById(id);
            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        // ═════════════════════════════════════════════════════════════
        // CREATE
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Create
        /// Shows the create form.
        /// </summary>
        [HttpGet]
        public ActionResult Create()
        {
            return View(new ItemViewModel());
        }

        /// <summary>
        /// POST: /Item/Create
        /// Creates a new root item.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ItemViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var item = new Item
                {
                    Name = model.Name,
                    Weight = model.Weight
                    // ParentId is null for root items
                };

                _itemService.CreateItem(item);
                TempData["Success"] = $"Item '{model.Name}' created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // ═════════════════════════════════════════════════════════════
        // EDIT
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Edit/5
        /// Shows the edit form pre-filled with existing data.
        /// </summary>
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var item = _itemService.GetItemById(id);
            if (item == null)
                return HttpNotFound();

            var model = new ItemViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Weight = item.Weight,
                ParentId = item.ParentId,
                IsProcessed = item.IsProcessed
            };

            return View(model);
        }

        /// <summary>
        /// POST: /Item/Edit/5
        /// Updates the item's Name and Weight.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ItemViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var item = new Item
                {
                    Id = model.Id,
                    Name = model.Name,
                    Weight = model.Weight
                };

                _itemService.UpdateItem(item);
                TempData["Success"] = $"Item '{model.Name}' updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // ═════════════════════════════════════════════════════════════
        // DELETE
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Delete/5
        /// Shows confirmation page before deleting.
        /// </summary>
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var item = _itemService.GetItemById(id);
            if (item == null)
                return HttpNotFound();

            return View(item);
        }

        /// <summary>
        /// POST: /Item/Delete/5
        /// Actually deletes the item after confirmation.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _itemService.DeleteItem(id);
                TempData["Success"] = "Item deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Delete", new { id });
            }
        }

        // ═════════════════════════════════════════════════════════════
        // PROCESS ITEM — THE CORE FEATURE
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Process/5
        /// Shows the process form where user can add child items.
        /// </summary>
        [HttpGet]
        public ActionResult Process(int id)
        {
            var item = _itemService.GetItemById(id);
            if (item == null)
                return HttpNotFound();

            var model = new ProcessItemViewModel
            {
                ParentId = item.Id,
                ParentName = item.Name,
                ParentWeight = item.Weight,
                RemainingWeight = _itemService.GetRemainingWeight(id),
                Children = new System.Collections.Generic.List<ChildItemViewModel>
                {
                    new ChildItemViewModel()  // Start with one empty row
                }
            };

            return View(model);
        }

        /// <summary>
        /// POST: /Item/Process
        /// Validates weights and creates child items.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Process(ProcessItemViewModel model)
        {
            // Remove empty child rows (user might have added extra rows)
            if (model.Children != null)
            {
                model.Children.RemoveAll(c =>
                    string.IsNullOrWhiteSpace(c.Name) && c.Weight == 0);
            }

            if (model.Children == null || !model.Children.Any())
            {
                ModelState.AddModelError("", "Please add at least one child item.");
            }

            if (!ModelState.IsValid)
            {
                // Re-fill display properties (they aren't posted back)
                var item = _itemService.GetItemById(model.ParentId);
                if (item != null)
                {
                    model.ParentName = item.Name;
                    model.ParentWeight = item.Weight;
                    model.RemainingWeight = _itemService.GetRemainingWeight(model.ParentId);
                }
                return View(model);
            }

            try
            {
                _itemService.ProcessItem(model.ParentId, model.Children);
                TempData["Success"] = "Item processed successfully! Children created.";
                return RedirectToAction("Details", new { id = model.ParentId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var item = _itemService.GetItemById(model.ParentId);
                if (item != null)
                {
                    model.ParentName = item.Name;
                    model.ParentWeight = item.Weight;
                    model.RemainingWeight = _itemService.GetRemainingWeight(model.ParentId);
                }
                return View(model);
            }
        }

        // ═════════════════════════════════════════════════════════════
        // TREE VIEW — RECURSIVE HIERARCHY DISPLAY
        // ═════════════════════════════════════════════════════════════

        /// <summary>
        /// GET: /Item/Tree
        /// Displays the complete item hierarchy as a tree.
        /// Uses a recursive partial view (_TreeNode) to render all levels.
        /// </summary>
        public ActionResult Tree()
        {
            var tree = _itemService.GetItemTree();
            return View(tree);
        }
    }
}
