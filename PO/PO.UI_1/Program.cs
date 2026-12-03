using PO.Application.Constraints;
using PO.Application.Service;
using PO.DAL;
using PO.Entities;
using PO.Repository;

namespace PO.UI_1;

internal class Program
{
    static async Task Main(string[] args)
    {
       
        using var dbContext = new PoDbContext();

        // ============================================
        // 1. CATEGORY
        // ============================================

        ICommonRepository<Category> categoryRepo =
            new CommonRepository<Category>(dbContext);

        CategoryServices categoryService = new CategoryServices(categoryRepo);

        await categoryService.RegisterCategoryAsync(new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await categoryService.RegisterCategoryAsync(new Category
        {
            CategoryName = "Furniture",
            Description = "Furniture products",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await categoryService.RegisterCategoryAsync(new Category
        {
            CategoryName = "Clothing",
            Description = "Clothing products",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var categories = await categoryService.GetAllCategoriesAsync();

        Console.WriteLine("\n========== CATEGORIES ==========");

        foreach (var c in categories)
            Console.WriteLine($"{c.Id} - {c.CategoryName} - {c.Description}");

        var categoryDetails = await categoryService.GetCategoryDetailsAsync(categories[0].Id);
        Console.WriteLine("\nCategory Details: " + categoryDetails?.CategoryName);


        // ============================================
        // 2. SUPPLIER
        // ============================================

        ICommonRepository<Supplier> supplierRepo =
            new CommonRepository<Supplier>(dbContext);

        SupplierServices supplierService = new SupplierServices(supplierRepo);

        await supplierService.RegisterSupplierAsync(new Supplier
        {
            Name = "ABC Suppliers",
            Address = "10 Main Road",
            City = "Chennai",
            Email = "abc@gmail.com",
            Phone = "9876543210",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await supplierService.RegisterSupplierAsync(new Supplier
        {
            Name = "XYZ Suppliers",
            Address = "20 Market Road",
            City = "Coimbatore",
            Email = "xyz@gmail.com",
            Phone = "9876543211",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await supplierService.RegisterSupplierAsync(new Supplier
        {
            Name = "PQR Suppliers",
            Address = "30 Gandhi Road",
            City = "Bangalore",
            Email = "pqr@gmail.com",
            Phone = "9876543212",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var suppliers = await supplierService.GetAllSuppliersAsync();

        Console.WriteLine("\n========== SUPPLIERS ==========");

        foreach (var s in suppliers)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.City}");

        var supplierDetails = await supplierService.GetSupplierDetailsAsync(suppliers[0].Id);
        Console.WriteLine("\nSupplier Details: " + supplierDetails?.Name);


        // ============================================
        // 3. CUSTOMER
        // ============================================

        ICommonRepository<Customer> customerRepo =
            new CommonRepository<Customer>(dbContext);

        CustomerServices customerService = new CustomerServices(customerRepo);

        await customerService.RegisterCustomerAsync(new Customer
        {
            Name = "Arun",
            Address = "Anna Nagar",
            City = "Chennai",
            Email = "arun@gmail.com",
            Phone = "9000000001",
            JoiningDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await customerService.RegisterCustomerAsync(new Customer
        {
            Name = "Kumar",
            Address = "Gandhipuram",
            City = "Coimbatore",
            Email = "kumar@gmail.com",
            Phone = "9000000002",
            JoiningDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await customerService.RegisterCustomerAsync(new Customer
        {
            Name = "Ravi",
            Address = "Salem Main Road",
            City = "Salem",
            Email = "ravi@gmail.com",
            Phone = "9000000003",
            JoiningDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var customers = await customerService.GetAllCustomersAsync();

        Console.WriteLine("\n========== CUSTOMERS ==========");

        foreach (var c in customers)
            Console.WriteLine($"{c.Id} - {c.Name} - {c.City}");

        var customerDetails = await customerService.GetCustomerDetailsAsync(customers[0].Id);
        Console.WriteLine("\nCustomer Details: " + customerDetails?.Name);


        // ============================================
        // 4. SHIPPER
        // ============================================

        ICommonRepository<Shipper> shipperRepo =
            new CommonRepository<Shipper>(dbContext);

        ShipperServices shipperService = new ShipperServices(shipperRepo);

        await shipperService.RegisterShipperAsync(new Shipper
        {
            Name = "Fast Delivery",
            Address = "Delivery Street",
            City = "Chennai",
            Phone = "9111111111",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await shipperService.RegisterShipperAsync(new Shipper
        {
            Name = "Quick Transport",
            Address = "Transport Street",
            City = "Coimbatore",
            Phone = "9222222222",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await shipperService.RegisterShipperAsync(new Shipper
        {
            Name = "Safe Shipping",
            Address = "Shipping Street",
            City = "Salem",
            Phone = "9333333333",
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var shippers = await shipperService.GetAllShippersAsync();

        Console.WriteLine("\n========== SHIPPERS ==========");

        foreach (var s in shippers)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.City}");

        var shipperDetails = await shipperService.GetShipperDetailsAsync(shippers[0].Id);
        Console.WriteLine("\nShipper Details: " + shipperDetails?.Name);


        // ============================================
        // 5. EMPLOYEE
        // ============================================

        ICommonRepository<Employee> employeeRepo =
            new CommonRepository<Employee>(dbContext);

        EmployeeServices employeeService = new EmployeeServices(employeeRepo);

        await employeeService.RegisterEmployeeAsync(new Employee
        {
            Name = "Vijay",
            Address = "RS Puram",
            City = "Coimbatore",
            JobTitle = "Manager",
            Email = "vijay@gmail.com",
            Phone = "9444444441",
            HireDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await employeeService.RegisterEmployeeAsync(new Employee
        {
            Name = "Ajith",
            Address = "T Nagar",
            City = "Chennai",
            JobTitle = "Developer",
            Email = "ajith@gmail.com",
            Phone = "9444444442",
            HireDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await employeeService.RegisterEmployeeAsync(new Employee
        {
            Name = "Surya",
            Address = "Fairlands",
            City = "Salem",
            JobTitle = "Accountant",
            Email = "surya@gmail.com",
            Phone = "9444444443",
            HireDate = DateTime.Now,
            IsActive = true,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var employees = await employeeService.GetAllEmployeesAsync();

        Console.WriteLine("\n========== EMPLOYEES ==========");

        foreach (var e in employees)
            Console.WriteLine($"{e.Id} - {e.Name} - {e.JobTitle}");

        var employeeDetails = await employeeService.GetEmployeeDetailsAsync(employees[0].Id);
        Console.WriteLine("\nEmployee Details: " + employeeDetails?.Name);


        // ============================================
        // 6. PRODUCT
        // ============================================

        // Get the inserted Category and Supplier IDs
        categories = await categoryService.GetAllCategoriesAsync();
        suppliers = await supplierService.GetAllSuppliersAsync();

        ICommonRepository<Product> productRepo =
            new CommonRepository<Product>(dbContext);

        ProductServices productService = new ProductServices(productRepo);

        await productService.RegisterProductAsync(new Product
        {
            ProductName = "Laptop",
            UnitPrice = 55000,
            UnitsInStock = 10,
            ReorderLevel = 5,
            Discontinued = false,
            CategoryId = categories[0].Id,
            SupplierId = suppliers[0].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await productService.RegisterProductAsync(new Product
        {
            ProductName = "Office Chair",
            UnitPrice = 5000,
            UnitsInStock = 20,
            ReorderLevel = 5,
            Discontinued = false,
            CategoryId = categories[1].Id,
            SupplierId = suppliers[1].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await productService.RegisterProductAsync(new Product
        {
            ProductName = "T-Shirt",
            UnitPrice = 800,
            UnitsInStock = 50,
            ReorderLevel = 10,
            Discontinued = false,
            CategoryId = categories[2].Id,
            SupplierId = suppliers[2].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var products = await productService.GetAllProductsAsync();

        Console.WriteLine("\n========== PRODUCTS ==========");

        foreach (var p in products)
            Console.WriteLine($"{p.Id} - {p.ProductName} - {p.UnitPrice}");

        var productDetails = await productService.GetProductDetailsAsync(products[0].Id);
        Console.WriteLine("\nProduct Details: " + productDetails?.ProductName);


        // ============================================
        // 7. ORDER
        // ============================================

        ICommonRepository<Order> orderRepo =
            new CommonRepository<Order>(dbContext);

        OrderServices orderService = new OrderServices(orderRepo);

        await orderService.RegisterOrderAsync(new Order
        {
            OrderDate = DateTime.Now,
            RequiredDate = DateTime.Now.AddDays(5),
            ShippedDate = DateTime.Now.AddDays(1),
            ShipAddress = "Anna Nagar",
            ShipCity = "Chennai",
            CustomerId = customers[0].Id,
            EmployeeId = employees[0].Id,
            ShipperId = shippers[0].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await orderService.RegisterOrderAsync(new Order
        {
            OrderDate = DateTime.Now,
            RequiredDate = DateTime.Now.AddDays(7),
            ShippedDate = DateTime.Now.AddDays(2),
            ShipAddress = "Gandhipuram",
            ShipCity = "Coimbatore",
            CustomerId = customers[1].Id,
            EmployeeId = employees[1].Id,
            ShipperId = shippers[1].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await orderService.RegisterOrderAsync(new Order
        {
            OrderDate = DateTime.Now,
            RequiredDate = DateTime.Now.AddDays(10),
            ShippedDate = DateTime.Now.AddDays(3),
            ShipAddress = "Fairlands",
            ShipCity = "Salem",
            CustomerId = customers[2].Id,
            EmployeeId = employees[2].Id,
            ShipperId = shippers[2].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var orders = await orderService.GetAllOrdersAsync();

        Console.WriteLine("\n========== ORDERS ==========");

        foreach (var o in orders)
            Console.WriteLine($"{o.Id} - {o.OrderDate} - {o.ShipCity}");

        var orderDetails = await orderService.GetOrderDetailsAsync(orders[0].Id);
        Console.WriteLine("\nOrder Details: " + orderDetails?.Id);


        // ============================================
        // 8. ORDER DETAIL
        // ============================================

        ICommonRepository<OrderDetail> orderDetailRepo =
            new CommonRepository<OrderDetail>(dbContext);

        OrderDetailServices orderDetailService =
            new OrderDetailServices(orderDetailRepo);

        await orderDetailService.RegisterOrderDetailAsync(new OrderDetail
        {
            OrderId = orders[0].Id,
            ProductId = products[0].Id,
            Quantity = 2,
            UnitPrice = products[0].UnitPrice,
            Discount = 0,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await orderDetailService.RegisterOrderDetailAsync(new OrderDetail
        {
            OrderId = orders[1].Id,
            ProductId = products[1].Id,
            Quantity = 3,
            UnitPrice = products[1].UnitPrice,
            Discount = 0,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await orderDetailService.RegisterOrderDetailAsync(new OrderDetail
        {
            OrderId = orders[2].Id,
            ProductId = products[2].Id,
            Quantity = 5,
            UnitPrice = products[2].UnitPrice,
            Discount = 0,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var orderDetailList = await orderDetailService.GetAllOrderDetailsAsync();

        Console.WriteLine("\n========== ORDER DETAILS ==========");

        foreach (var od in orderDetailList)
            Console.WriteLine($"{od.Id} - Order ID: {od.OrderId} - Product ID: {od.ProductId} - Quantity: {od.Quantity}");

        var orderDetailRecord =
            await orderDetailService.GetOrderDetailDetailsAsync(orderDetailList[0].Id);

        Console.WriteLine("\nOrder Detail ID: " + orderDetailRecord?.Id);


        // ============================================
        // 9. INVOICE
        // ============================================

        ICommonRepository<Invoice> invoiceRepo =
            new CommonRepository<Invoice>(dbContext);

        InvoiceServices invoiceService = new InvoiceServices(invoiceRepo);

        await invoiceService.RegisterInvoiceAsync(new Invoice
        {
            InvoiceNumber = "INV001",
            InvoiceDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(30),
            TaxAmount = 100,
            TotalAmount = 55100,
            IsPaid = false,
            OrderId = orders[0].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await invoiceService.RegisterInvoiceAsync(new Invoice
        {
            InvoiceNumber = "INV002",
            InvoiceDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(30),
            TaxAmount = 500,
            TotalAmount = 5500,
            IsPaid = false,
            OrderId = orders[1].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        await invoiceService.RegisterInvoiceAsync(new Invoice
        {
            InvoiceNumber = "INV003",
            InvoiceDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(30),
            TaxAmount = 200,
            TotalAmount = 4200,
            IsPaid = true,
            OrderId = orders[2].Id,
            CreatedBy = "Admin",
            CreatedOn = DateTime.Now
        });

        var invoices = await invoiceService.GetAllInvoicesAsync();

        Console.WriteLine("\n========== INVOICES ==========");

        foreach (var i in invoices)
            Console.WriteLine($"{i.Id} - {i.InvoiceNumber} - {i.TotalAmount}");

        var invoiceDetails =
            await invoiceService.GetInvoiceDetailsAsync(invoices[0].Id);

        Console.WriteLine("\nInvoice Details: " + invoiceDetails?.InvoiceNumber);

        Console.WriteLine("\nAll operations completed!");

    }
}
