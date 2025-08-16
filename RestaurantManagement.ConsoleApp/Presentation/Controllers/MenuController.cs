using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for managing restaurant menu
    /// </summary>
    internal class MenuController
    {
        private readonly IMenuService _menuService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        public MenuController(
            IMenuService menuService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
            _menuService = menuService ?? throw new ArgumentNullException(nameof(menuService));
            _inputHandler = inputHandler ?? throw new ArgumentNullException(nameof(inputHandler));
            _outputHandler = outputHandler ?? throw new ArgumentNullException(nameof(outputHandler));
        }

        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    DisplayMenuMainScreen();
                    string choice = _inputHandler.GetMenuChoice("Please select a function: ");

                    switch (choice)
                    {
                        case "1":
                            ManageCategories();
                            break;
                        case "2":
                            ManageMenuItems();
                            break;
                        case "3":
                            ViewFullMenu();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _outputHandler.DisplayError($"An error occurred: {ex.Message}");
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void DisplayMenuMainScreen()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("MENU MANAGEMENT");
            System.Console.WriteLine("1. Manage food categories");
            System.Console.WriteLine("2. Manage menu items");
            System.Console.WriteLine("3. View full menu");
            System.Console.WriteLine("0. Go back");
            System.Console.WriteLine();
        }

        #region Category Management

        private void ManageCategories()
        {
            bool exit = false;

            while (!exit)
            {
                _outputHandler.ClearAndReset();
                _outputHandler.DisplayHeader("FOOD CATEGORY MANAGEMENT");
                System.Console.WriteLine("1. View all categories");
                System.Console.WriteLine("2. Add new category");
                System.Console.WriteLine("3. Update category");
                System.Console.WriteLine("4. Delete/deactivate category");
                System.Console.WriteLine("0. Go back");
                System.Console.WriteLine();

                string choice = _inputHandler.GetMenuChoice("Please select a function: ");
                if (Enum.TryParse(choice, out CategoryMenuOption selectedOption))
                {
                    switch (selectedOption)
                    {
                        case CategoryMenuOption.ViewAllCategories:
                            ViewAllCategories();
                            break;
                        case CategoryMenuOption.AddNewCategory:
                            AddCategory();
                            break;
                        case CategoryMenuOption.UpdateCategory:
                            UpdateCategory();
                            break;
                        case CategoryMenuOption.DeleteOrDeactivateCategory:
                            DeleteOrDeactivateCategory();
                            break;
                        case CategoryMenuOption.GoBack:
                            exit = true;
                            break;
                        default:
                            _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                            break;
                    }
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void ViewAllCategories()
        {
            _outputHandler.ClearAndReset();
            var categories = _menuService.GetAllCategories();

            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system.");
                return;
            }

            _outputHandler.DisplayHeader($"CATEGORY LIST (Total: {categories.Count})");
            DisplayCategoryList(categories);
        }

        private void AddCategory()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD NEW CATEGORY");

            string name = _inputHandler.GetValidInput("Category name: ", "Category name");
            string description = _inputHandler.GetMenuChoice("Description: ");

            int displayOrder = 0;
            string displayOrderStr = _inputHandler.GetMenuChoice("Display order (number): ");
            if (!string.IsNullOrWhiteSpace(displayOrderStr) && !int.TryParse(displayOrderStr, out displayOrder))
            {
                displayOrder = 0;
            }

            // T?o danh m?c m?i
            MenuCategory category = new MenuCategory(name, description, displayOrder);
            _menuService.CreateCategory(category);

            _outputHandler.DisplayMessage($"Successfully added category: {name}");
        }

        private void UpdateCategory()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("UPDATE CATEGORY");

            // Display category list
            var categories = _menuService.GetAllCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system.");
                return;
            }

            DisplayCategoryList(categories);

            // Select category to update
            string categoryId = _inputHandler.GetValidInput("Enter category ID to update: ", "Category ID");
            var category = _menuService.GetCategoryById(categoryId);

            if (category == null)
            {
                _outputHandler.DisplayMessage("Category does not exist.");
                return;
            }

            _outputHandler.DisplayHeader($"UPDATE CATEGORY: {category.Name}");

            // Update information
            System.Console.WriteLine($"Current name: {category.Name}");
            string name = _inputHandler.GetMenuChoice("New name (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(name))
            {
                category.Name = name;
            }

            System.Console.WriteLine($"Current description: {category.Description}");
            string description = _inputHandler.GetMenuChoice("New description (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(description))
            {
                category.Description = description;
            }

            System.Console.WriteLine($"Current display order: {category.DisplayOrder}");
            string displayOrderStr = _inputHandler.GetMenuChoice("New display order (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(displayOrderStr) && int.TryParse(displayOrderStr, out int displayOrder))
            {
                category.DisplayOrder = displayOrder;
            }

            // Luu thông tin c?p nh?t
            _menuService.UpdateCategory(category);
            _outputHandler.DisplayMessage($"Successfully updated category: {category.Name}");
        }

        private void DeleteOrDeactivateCategory()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("DELETE/DEACTIVATE CATEGORY");

            // Display category list
            var categories = _menuService.GetAllCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system.");
                return;
            }

            DisplayCategoryList(categories);

            // Select category to delete/deactivate
            string categoryId = _inputHandler.GetValidInput("Enter category ID to delete/deactivate: ", "Category ID");
            var category = _menuService.GetCategoryById(categoryId);

            if (category == null)
            {
                _outputHandler.DisplayMessage("Category does not exist.");
                return;
            }

            _outputHandler.DisplayHeader($"DELETE/DEACTIVATE CATEGORY: {category.Name}");
            System.Console.WriteLine("Select action:");
            System.Console.WriteLine("1. Delete category completely (only if no menu items belong to this category)");
            System.Console.WriteLine("2. Deactivate category (will not show in menu)");
            System.Console.WriteLine("0. Cancel");

            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            switch (choice)
            {
                case "1":
                    try
                    {
                        _menuService.DeleteCategory(category.Id);
                        _outputHandler.DisplayMessage($"Successfully deleted category: {category.Name}");
                    }
                    catch (Exception ex)
                    {
                        _outputHandler.DisplayError($"Unable to delete category: {ex.Message}");
                    }
                    break;
                case "2":
                    _menuService.DeactivateCategory(category.Id);
                    _outputHandler.DisplayMessage($"Successfully deactivated category: {category.Name}");
                    break;
                case "0":
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid selection.");
                    break;
            }
        }

        private void DisplayCategoryList(List<MenuCategory> categories)
        {
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"ID",-10} | {"Category Name",-25} | {"Order",-8} | {"Status",-10} | {"Description",-20}");
            System.Console.WriteLine(new string('-', 80));

            foreach (var category in categories.OrderBy(c => c.DisplayOrder))
            {
                string shortId = category.Id.Length > 8 ? category.Id.Substring(0, 8) : category.Id;
                string status = category.IsActive ? "Active" : "Inactive";
                string description = category.Description?.Length > 20 ? category.Description.Substring(0, 17) + "..." : category.Description ?? "";

                System.Console.WriteLine($"{shortId,-10} | {category.Name,-25} | {category.DisplayOrder,-8} | {status,-10} | {description,-20}");
            }

            System.Console.WriteLine(new string('-', 80));
        }

        #endregion

        #region MenuItem Management

        private void ManageMenuItems()
        {
            bool exit = false;

            while (!exit)
            {
                _outputHandler.ClearAndReset();
                _outputHandler.DisplayHeader("MENU ITEM MANAGEMENT");
                System.Console.WriteLine("1. View all menu items");
                System.Console.WriteLine("2. View menu items by category");
                System.Console.WriteLine("3. Add new menu item");
                System.Console.WriteLine("4. Update menu item information");
                System.Console.WriteLine("5. Delete/deactivate menu item");
                System.Console.WriteLine("6. Manage menu item options");
                System.Console.WriteLine("0. Go back");
                System.Console.WriteLine();

                string choice = _inputHandler.GetMenuChoice("Enter choice: ");

                switch (choice)
                {
                    case "1":
                        ViewAllMenuItems();
                        break;
                    case "2":
                        ViewMenuItemsByCategory();
                        break;
                    case "3":
                        AddMenuItem();
                        break;
                    case "4":
                        UpdateMenuItem();
                        break;
                    case "5":
                        DeleteOrDeactivateMenuItem();
                        break;
                    case "6":
                        ManageMenuItemOptions();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                        break;
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void ViewAllMenuItems()
        {
            _outputHandler.ClearAndReset();
            var items = _menuService.GetAllMenuItems();

            if (items.Count == 0)
            {
                _outputHandler.DisplayMessage("No menu items found in the system.");
                return;
            }

            _outputHandler.DisplayHeader($"MENU ITEM LIST (Total: {items.Count})");
            DisplayMenuItemList(items);
        }

        private void ViewMenuItemsByCategory()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("VIEW MENU ITEMS BY CATEGORY");

            // Display category list
            var categories = _menuService.GetAllCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system.");
                return;
            }

            DisplayCategoryList(categories);

            // Select category to view menu items
            string categoryId = _inputHandler.GetValidInput("Enter category ID to view: ", "Category ID");
            var category = _menuService.GetCategoryById(categoryId);

            if (category == null)
            {
                _outputHandler.DisplayMessage("Category not found.");
                return;
            }

            var items = _menuService.GetMenuItemsByCategory(categoryId);

            if (items.Count == 0)
            {
                _outputHandler.DisplayMessage($"No menu items found in category '{category.Name}'.");
                return;
            }

            _outputHandler.DisplayHeader($"MENU ITEM LIST (Category: '{category.Name}', Total: {items.Count})");
            DisplayMenuItemList(items);
        }

        private void AddMenuItem()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD NEW MENU ITEM");

            // Check if there are any categories
            var categories = _menuService.GetAllCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system. Please create a category first.");
                return;
            }

            DisplayCategoryList(categories);

            // Enter new menu item information
            string name = _inputHandler.GetValidInput("Menu item name: ", "Menu item name");
            string description = _inputHandler.GetMenuChoice("Description: ");

            decimal price = 0;
            string priceStr = _inputHandler.GetValidInput("Price: ", "Price");
            if (!decimal.TryParse(priceStr, out price) || price < 0)
            {
                _outputHandler.DisplayMessage("Invalid price. Using default value 0.");
                price = 0;
            }

            string categoryId = _inputHandler.GetValidInput("Category ID: ", "Category ID");
            if (!_menuService.GetCategoryById(categoryId)?.IsActive ?? true)
            {
                _outputHandler.DisplayMessage("Category does not exist or is not active.");
                return;
            }

            int prepTime = 0;
            string prepTimeStr = _inputHandler.GetMenuChoice("Preparation time (minutes, default 15): ");
            if (!string.IsNullOrWhiteSpace(prepTimeStr) && !int.TryParse(prepTimeStr, out prepTime))
            {
                prepTime = 15;
            }

            string imageUrl = _inputHandler.GetMenuChoice("Image URL (optional): ");

            string isVegStr = _inputHandler.GetMenuChoice("Vegetarian? (y/n): ");
            bool isVegetarian = isVegStr.ToLower() == "y";

            string isSpicyStr = _inputHandler.GetMenuChoice("Spicy? (y/n): ");
            bool isSpicy = isSpicyStr.ToLower() == "y";

            // Create new menu item
            MenuItem item = new MenuItem(name, description, price, categoryId)
            {
                PreparationTimeMinutes = prepTime > 0 ? prepTime : 15,
                ImageUrl = imageUrl,
                IsVegetarian = isVegetarian,
                IsSpicy = isSpicy
            };

            _menuService.CreateMenuItem(item);
            _outputHandler.DisplayMessage($"Successfully added menu item: {name}");
        }

        private void UpdateMenuItem()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("UPDATE MENU ITEM");

            // Display current menu items
            var items = _menuService.GetAllMenuItems();
            if (items.Count == 0)
            {
                _outputHandler.DisplayMessage("No menu items found in the system.");
                return;
            }

            DisplayMenuItemList(items);

            // Select menu item to update
            string itemId = _inputHandler.GetValidInput("Enter menu item ID to update: ", "Menu item ID");
            var item = _menuService.GetMenuItemById(itemId);

            if (item == null)
            {
                _outputHandler.DisplayMessage("Menu item does not exist.");
                return;
            }

            _outputHandler.DisplayHeader($"UPDATE MENU ITEM: {item.Name}");

            // Update information
            System.Console.WriteLine($"Current name: {item.Name}");
            string name = _inputHandler.GetMenuChoice("New name (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(name))
            {
                item.Name = name;
            }

            System.Console.WriteLine($"Current description: {item.Description}");
            string description = _inputHandler.GetMenuChoice("New description (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(description))
            {
                item.Description = description;
            }

            System.Console.WriteLine($"Current price: {item.Price}");
            string priceStr = _inputHandler.GetMenuChoice("New price (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(priceStr) && decimal.TryParse(priceStr, out decimal price) && price >= 0)
            {
                item.Price = price;
            }

            System.Console.WriteLine($"Current category: {item.CategoryId}");
            // Display category list
            var categories = _menuService.GetAllCategories();
            if (categories.Count > 0)
            {
                DisplayCategoryList(categories);
                string categoryId = _inputHandler.GetMenuChoice("New category ID (leave blank if no change): ");
                if (!string.IsNullOrWhiteSpace(categoryId) && categories.Any(c => c.Id == categoryId && c.IsActive))
                {
                    item.CategoryId = categoryId;
                }
            }

            System.Console.WriteLine($"Current preparation time: {item.PreparationTimeMinutes} minutes");
            string prepTimeStr = _inputHandler.GetMenuChoice("New preparation time (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(prepTimeStr) && int.TryParse(prepTimeStr, out int prepTime) && prepTime > 0)
            {
                item.PreparationTimeMinutes = prepTime;
            }

            System.Console.WriteLine($"Current image URL: {item.ImageUrl}");
            string imageUrl = _inputHandler.GetMenuChoice("New image URL (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                item.ImageUrl = imageUrl;
            }

            System.Console.WriteLine($"Current vegetarian status: {(item.IsVegetarian ? "Yes" : "No")}");
            string isVegStr = _inputHandler.GetMenuChoice("Vegetarian? (y/n, leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(isVegStr))
            {
                item.IsVegetarian = isVegStr.ToLower() == "y";
            }

            System.Console.WriteLine($"Current spicy status: {(item.IsSpicy ? "Yes" : "No")}");
            string isSpicyStr = _inputHandler.GetMenuChoice("Spicy? (y/n, leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(isSpicyStr))
            {
                item.IsSpicy = isSpicyStr.ToLower() == "y";
            }

            // Save updated information
            _menuService.UpdateMenuItem(item);
            _outputHandler.DisplayMessage($"Updated menu item: {item.Name}");
        }

        private void DeleteOrDeactivateMenuItem()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("DELETE/DEACTIVATE MENU ITEM");

            // Display menu item list
            var items = _menuService.GetAllMenuItems();
            if (items.Count == 0)
            {
                _outputHandler.DisplayMessage("No menu items found in the system.");
                return;
            }

            DisplayMenuItemList(items);

            // Select menu item to delete/deactivate
            string itemId = _inputHandler.GetValidInput("Enter menu item ID to delete/deactivate: ", "Menu item ID");
            var item = _menuService.GetMenuItemById(itemId);

            if (item == null)
            {
                _outputHandler.DisplayMessage("Menu item does not exist.");
                return;
            }

            _outputHandler.DisplayHeader($"DELETE/DEACTIVATE MENU ITEM: {item.Name}");
            System.Console.WriteLine("Select action:");
            System.Console.WriteLine("1. Delete menu item completely");
            System.Console.WriteLine("2. Deactivate menu item (will not show in menu)");
            System.Console.WriteLine("0. Cancel");

            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            switch (choice)
            {
                case "1":
                    _menuService.DeleteMenuItem(item.Id);
                    _outputHandler.DisplayMessage($"Successfully deleted menu item: {item.Name}");
                    break;
                case "2":
                    _menuService.DeactivateMenuItem(item.Id);
                    _outputHandler.DisplayMessage($"Successfully deactivated menu item: {item.Name}");
                    break;
                case "0":
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid selection.");
                    break;
            }
        }

        private void ManageMenuItemOptions()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("MENU ITEM OPTION MANAGEMENT");

            // Display menu item list
            var items = _menuService.GetAllMenuItems();
            if (items.Count == 0)
            {
                _outputHandler.DisplayMessage("No menu items found in the system.");
                return;
            }

            DisplayMenuItemList(items);

            // Select menu item to manage options
            string itemId = _inputHandler.GetValidInput("Enter menu item ID to manage options: ", "Menu item ID");
            var item = _menuService.GetMenuItemById(itemId);

            if (item == null)
            {
                _outputHandler.DisplayMessage("Menu item does not exist.");
                return;
            }

            bool backToMenu = false;
            while (!backToMenu)
            {
                _outputHandler.ClearAndReset();
                _outputHandler.DisplayHeader($"MANAGE OPTIONS FOR MENU ITEM: {item.Name}");

                // Display current options
                if (item.Options.Count > 0)
                {
                    System.Console.WriteLine("Current options:");
                    System.Console.WriteLine(new string('-', 60));
                    System.Console.WriteLine($"{"ID",-8} | {"Option Name",-25} | {"Additional Price",-10} | {"Default",-8}");
                    System.Console.WriteLine(new string('-', 60));

                    foreach (var option in item.Options)
                    {
                        string shortId = option.Id.Length > 6 ? option.Id.Substring(0, 6) : option.Id;
                        System.Console.WriteLine($"{shortId,-8} | {option.Name,-25} | {option.AdditionalPrice,-10:C0} | {(option.IsDefault ? "Yes" : "No"),-8}");
                    }

                    System.Console.WriteLine(new string('-', 60));
                }
                else
                {
                    System.Console.WriteLine("This menu item has no options yet.");
                }

                System.Console.WriteLine("\nSelect action:");
                System.Console.WriteLine("1. Add new option");
                System.Console.WriteLine("2. Edit option");
                System.Console.WriteLine("3. Delete option");
                System.Console.WriteLine("0. Go back");

                string choice = _inputHandler.GetMenuChoice("Your choice: ");
                if (Enum.TryParse(choice, out MenuItemOptionAction selectedAction))
                {
                    switch (selectedAction)
                    {
                        case MenuItemOptionAction.AddNewOption:
                            AddMenuItemOption(item);
                            break;
                        case MenuItemOptionAction.EditOption:
                            EditMenuItemOption(item);
                            break;
                        case MenuItemOptionAction.DeleteOption:
                            RemoveMenuItemOption(item);
                            break;
                        case MenuItemOptionAction.GoBack:
                            backToMenu = true;
                            break;
                        default:
                            _outputHandler.DisplayMessage("Invalid selection.");
                            _inputHandler.WaitForKeyPress();
                            break;
                    }

                    // If there are changes, update the menu item
                    if (selectedAction == MenuItemOptionAction.AddNewOption || 
                        selectedAction == MenuItemOptionAction.EditOption || 
                        selectedAction == MenuItemOptionAction.DeleteOption)
                    {
                        _menuService.UpdateMenuItem(item);
                    }
                }
            }
        }

        private void AddMenuItemOption(MenuItem item)
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD NEW OPTION");

            string name = _inputHandler.GetValidInput("Option name: ", "Option name");

            decimal additionalPrice = 0;
            string priceStr = _inputHandler.GetValidInput("Additional price: ", "Additional price");
            if (!decimal.TryParse(priceStr, out additionalPrice) || additionalPrice < 0)
            {
                _outputHandler.DisplayMessage("Invalid additional price. Using default value 0.");
                additionalPrice = 0;
            }

            string isDefaultStr = _inputHandler.GetMenuChoice("Set as default? (y/n): ");
            bool isDefault = isDefaultStr.ToLower() == "y";

            // Create new option
            var option = new MenuItemOption
            {
                Name = name,
                AdditionalPrice = additionalPrice,
                IsDefault = isDefault
            };

            item.Options.Add(option);
            _outputHandler.DisplayMessage($"Successfully added option: {name}");
            _inputHandler.WaitForKeyPress();
        }

        private void EditMenuItemOption(MenuItem item)
        {
            if (item.Options.Count == 0)
            {
                _outputHandler.DisplayMessage("This dish does not have any options yet.");
                _inputHandler.WaitForKeyPress();
                return;
            }

            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("EDIT OPTION");

            // Select option to edit
            string optionId = _inputHandler.GetValidInput("Enter the ID of the option to edit: ", "Option ID");
            var option = item.Options.FirstOrDefault(o => o.Id == optionId);

            if (option == null)
            {
                _outputHandler.DisplayMessage("Option does not exist.");
                _inputHandler.WaitForKeyPress();
                return;
            }

            System.Console.WriteLine($"Current name: {option.Name}");
            string name = _inputHandler.GetMenuChoice("New name (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(name))
            {
                option.Name = name;
            }

            System.Console.WriteLine($"Current additional price: {option.AdditionalPrice}");
            string priceStr = _inputHandler.GetMenuChoice("New additional price (leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(priceStr) && decimal.TryParse(priceStr, out decimal price) && price >= 0)
            {
                option.AdditionalPrice = price;
            }

            System.Console.WriteLine($"Default: {(option.IsDefault ? "Yes" : "No")}");
            string isDefaultStr = _inputHandler.GetMenuChoice("Set as default? (y/n, leave blank if no change): ");
            if (!string.IsNullOrWhiteSpace(isDefaultStr))
            {
                option.IsDefault = isDefaultStr.ToLower() == "y";
            }

            _outputHandler.DisplayMessage($"Successfully updated option: {option.Name}");
            _inputHandler.WaitForKeyPress();
        }

        private void RemoveMenuItemOption(MenuItem item)
        {
            if (item.Options.Count == 0)
            {
                _outputHandler.DisplayMessage("This dish does not have any options yet.");
                _inputHandler.WaitForKeyPress();
                return;
            }

            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("REMOVE OPTION");

            // Select option to remove
            string optionId = _inputHandler.GetValidInput("Enter the ID of the option to remove: ", "Option ID");
            var option = item.Options.FirstOrDefault(o => o.Id == optionId);

            if (option == null)
            {
                _outputHandler.DisplayMessage("Option does not exist.");
                _inputHandler.WaitForKeyPress();
                return;
            }

            item.Options.Remove(option);
            _outputHandler.DisplayMessage($"Successfully removed option: {option.Name}");
            _inputHandler.WaitForKeyPress();
        }

        private void ViewFullMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("RESTAURANT MENU");

            var categories = _menuService.GetActiveCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found in the system.");
                return;
            }

            foreach (var category in categories.OrderBy(c => c.DisplayOrder))
            {
                var items = _menuService.GetMenuItemsByCategory(category.Id).Where(i => i.IsActive).ToList();
                if (items.Count == 0)
                    continue;

                System.Console.WriteLine($"\n=== {category.Name.ToUpper()} ===");
                if (!string.IsNullOrWhiteSpace(category.Description))
                {
                    System.Console.WriteLine($"{category.Description}\n");
                }

                foreach (var item in items)
                {
                    System.Console.WriteLine($"{item.Name} - {item.Price:C0}");
                    System.Console.WriteLine($"  {item.Description}");

                    if (item.IsVegetarian)
                        System.Console.Write(" [Vegetarian]");
                    if (item.IsSpicy)
                        System.Console.Write(" [Spicy]");
                    if (item.IsVegetarian || item.IsSpicy)
                        System.Console.WriteLine();

                    if (item.Options.Count > 0)
                    {
                        System.Console.WriteLine("  Options:");
                        foreach (var option in item.Options)
                        {
                            string defaultMark = option.IsDefault ? " (default)" : "";
                            System.Console.WriteLine($"    - {option.Name}: +{option.AdditionalPrice:C0}{defaultMark}");
                        }
                    }

                    System.Console.WriteLine();
                }
            }
        }

        private void DisplayMenuItemList(List<MenuItem> items)
        {
            System.Console.WriteLine(new string('-', 100));
            System.Console.WriteLine($"{"ID",-10} | {"Menu Item Name",-25} | {"Price",-10} | {"Category",-12} | {"Vegetarian",-10} | {"Spicy",-10} | {"Status",-10}");
            System.Console.WriteLine(new string('-', 100));

            foreach (var item in items)
            {
                // Get category name if available
                var category = _menuService.GetCategoryById(item.CategoryId);
                string categoryName = category?.Name ?? "Unknown";

                string shortId = item.Id.Length > 8 ? item.Id.Substring(0, 8) : item.Id;
                string vegMark = item.IsVegetarian ? "Yes" : "No";
                string spicyMark = item.IsSpicy ? "Yes" : "No";
                string status = item.IsActive ? "Active" : "Hidden";

                System.Console.WriteLine($"{shortId,-10} | {item.Name,-25} | {item.Price,-10:C0} | {categoryName,-12} | {vegMark,-10} | {spicyMark,-10} | {status,-10}");
            }

            System.Console.WriteLine(new string('-', 100));
        }

        #endregion

        // Define an enum for menu item options
        private enum MenuItemOptionAction
        {
            AddNewOption = 1,
            EditOption,
            DeleteOption,
            GoBack = 0
        }

        // Define an enum for category menu options
        private enum CategoryMenuOption
        {
            ViewAllCategories = 1,
            AddNewCategory,
            UpdateCategory,
            DeleteOrDeactivateCategory,
            GoBack = 0
        }
    }
}
