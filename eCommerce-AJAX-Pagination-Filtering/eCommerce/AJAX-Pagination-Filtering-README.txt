AJAX PRODUCT FILTERING AND PAGINATION

Implemented in the existing ASP.NET Core MVC project using JavaScript Fetch API.

Files changed:
1. eCommerce.Mvc.UI/Areas/Products/Controllers/HomeController.cs
   - Index loads category options and returns the page shell.
   - GetProducts accepts searchTerm, categoryId, minPrice, maxPrice, sortOrder, page and pageSize.
   - Filters/sorts the cached product list, applies Skip/Take pagination and returns JSON.
   - CatWiseProducts preserves the existing category-wise URL.
   - Details action remains available.

2. eCommerce.Mvc.UI/Areas/Products/Views/Home/Index.cshtml
   - Adds search, category, minimum/maximum price, sorting and page-size controls.
   - Product list and pagination are populated asynchronously.

3. eCommerce.Mvc.UI/wwwroot/js/products.js
   - Uses fetch() to call GetProducts.
   - Updates product cards and pagination without a full page refresh.
   - Debounces the search input and resets to page 1 when filters change.

How to run:
1. Extract the ZIP.
2. Open eCommerce.slnx (or the solution file) in Visual Studio.
3. Confirm the SQL Server connection string in eCommerce.Dal/ECommerceDbContext.cs is valid for your machine.
4. Run the eCommerce.Mvc.UI project.
5. Open /Products/Home/Index.
6. Try search, category, price range, sorting and pagination. The browser Network tab should show Fetch/XHR requests to GetProducts.

Note: The environment used to prepare this ZIP did not have the .NET SDK installed, so a dotnet build could not be run here. Build and run once in Visual Studio to verify against your local SQL Server/database.
