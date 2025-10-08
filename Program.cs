using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

class Program
{
    static void Main(string[] args)
    {
        using var context = new InventoryContext();

        while (true)
        {
            Console.WriteLine("\n=== Inventory Management ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Manage Customers");
            Console.WriteLine("6. Create Invoice");
            Console.WriteLine("7. View Invoices");
            Console.WriteLine("8. View Invoice Details");
            Console.WriteLine("9. Export Invoice");
            Console.WriteLine("10. Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct(context);
                    break;
                case "2":
                    ViewProducts(context);
                    break;
                case "3":
                    UpdateProduct(context);
                    break;
                case "4":
                    DeleteProduct(context);
                    break;
                case "5":
                    ManageCustomers(context);
                    break;
                case "6":
                    CreateInvoice(context);
                    break;
                case "7":
                    ViewInvoices(context);
                    break;
                case "8":
                    ViewInvoiceDetails(context);
                    break;
                case "9":
                    ExportInvoice(context);
                    break;
                // exit program
                case "10":
                    return; 

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void AddProduct(InventoryContext context)
    {
        Console.Write("Enter product name: ");
        var name = Console.ReadLine();

        Console.Write("Enter price: ");
        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Enter quantity: ");
        int quantity = int.Parse(Console.ReadLine());

        var product = new Product { Name = name, Price = price, Quantity = quantity };
        context.Products.Add(product);
        context.SaveChanges();

        Console.WriteLine("✅ Product added successfully!");
    }

    static void ViewProducts(InventoryContext context)
    {
        var products = context.Products.ToList();
        Console.WriteLine("\n--- Products ---");
        foreach (var p in products)
        {
            Console.WriteLine($"{p.ProductId} | {p.Name} | Qty: {p.Quantity} | Price: {p.Price}");
        }
    }

    static void UpdateProduct(InventoryContext context)
    {
        Console.Write("Enter Product ID to update: ");
        int id = int.Parse(Console.ReadLine());

        var product = context.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("❌ Product not found.");
            return;
        }

        Console.Write("Enter new name (leave blank to keep): ");
        var newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName)) product.Name = newName;

        Console.Write("Enter new price (leave blank to keep): ");
        var priceInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(priceInput)) product.Price = decimal.Parse(priceInput);

        Console.Write("Enter new quantity (leave blank to keep): ");
        var qtyInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(qtyInput)) product.Quantity = int.Parse(qtyInput);

        context.SaveChanges();
        Console.WriteLine("✅ Product updated!");
    }

    static void DeleteProduct(InventoryContext context)
    {
        Console.Write("Enter Product ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        var product = context.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("❌ Product not found.");
            return;
        }

        context.Products.Remove(product);
        context.SaveChanges();
        Console.WriteLine("✅ Product deleted!");
    }

    static void ManageCustomers(InventoryContext context)
    {
        Console.WriteLine("\n--- Customer Management ---");
        Console.WriteLine("1. Add Customer");
        Console.WriteLine("2. View Customers");
        Console.Write("Choose: ");
        var choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();

            Console.Write("Enter email: ");
            var email = Console.ReadLine();

            Console.Write("Enter phone: ");
            var phone = Console.ReadLine();

            var customer = new Customer { Name = name, Email = email, Phone = phone };
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine("✅ Customer added!");
        }
        else if (choice == "2")
        {
            var customers = context.Customers.ToList();
            Console.WriteLine("\n--- Customers ---");
            foreach (var c in customers)
            {
                Console.WriteLine($"{c.CustomerId} | {c.Name} | {c.Email} | {c.Phone}");
            }
        }
    }

    static void CreateInvoice(InventoryContext context)
    {
        Console.Write("Enter Customer ID: ");
        int customerId = int.Parse(Console.ReadLine());

        var customer = context.Customers.Find(customerId);
        if (customer == null)
        {
            Console.WriteLine("❌ Customer not found.");
            return;
        }

        var invoice = new Invoice { CustomerId = customerId, Date = DateTime.Now };
        context.Invoices.Add(invoice);
        context.SaveChanges();

        while (true)
        {
            Console.Write("Enter Product ID (or 0 to finish): ");
            int productId = int.Parse(Console.ReadLine());
            if (productId == 0) break;

            var product = context.Products.Find(productId);
            if (product == null)
            {
                Console.WriteLine("❌ Product not found.");
                continue;
            }

            Console.Write("Enter quantity: ");
            int qty = int.Parse(Console.ReadLine());

            if (qty > product.Quantity)
            {
                Console.WriteLine("❌ Not enough stock.");
                continue;
            }

            var item = new InvoiceItem
            {
                InvoiceId = invoice.InvoiceId,
                ProductId = productId,
                Quantity = qty,
                TotalPrice = product.Price * qty
            };

            context.InvoiceItems.Add(item);

            // reduce stock
            product.Quantity -= qty;
            context.SaveChanges();

            Console.WriteLine($"✅ Added {qty} x {product.Name} to invoice.");
        }

        Console.WriteLine("✅ Invoice created successfully!");
    }

        static void ViewInvoices(InventoryContext context)
        {
            var invoices = context.Invoices
                .Select(i => new
                {
                    i.InvoiceId,
                    CustomerName = i.Customer.Name,
                    i.Date,
                    Total = i.InvoiceItems.Sum(item => item.TotalPrice)
                })
                .ToList();

            Console.WriteLine("\n--- Invoices ---");
            foreach (var inv in invoices)
            {
                Console.WriteLine($"Invoice {inv.InvoiceId} | {inv.CustomerName} | {inv.Date} | Total: {inv.Total}");
            }
        }
        static void ViewInvoiceDetails(InventoryContext context)
        {
            Console.Write("Enter Invoice ID: ");
            int id = int.Parse(Console.ReadLine());

            var invoice = context.Invoices
                .Where(i => i.InvoiceId == id)
                .Select(i => new
                {
                    i.InvoiceId,
                    i.Date,
                    CustomerName = i.Customer.Name,
                    Items = i.InvoiceItems.Select(it => new
                    {
                        it.Product.Name,
                        it.Quantity,
                        it.TotalPrice
                    }).ToList()
                })
                .FirstOrDefault();

            if (invoice == null)
            {
                Console.WriteLine("❌ Invoice not found.");
                return;
            }

            Console.WriteLine($"\n=== Invoice {invoice.InvoiceId} ===");
            Console.WriteLine($"Customer: {invoice.CustomerName}");
            Console.WriteLine($"Date: {invoice.Date}");
            Console.WriteLine("\nItems:");

            decimal grandTotal = 0;
            foreach (var item in invoice.Items)
            {
                Console.WriteLine($"{item.Name} | Qty: {item.Quantity} | Price: {item.TotalPrice}");
                grandTotal += item.TotalPrice;
            }

            Console.WriteLine($"---\nTotal: {grandTotal}");
        }

        static void ExportInvoice(InventoryContext context)
        {
            Console.Write("Enter Invoice ID to export: ");
            int id = int.Parse(Console.ReadLine());

            var invoice = context.Invoices
                .Where(i => i.InvoiceId == id)
                .Select(i => new
                {
                    i.InvoiceId,
                    i.Date,
                    CustomerName = i.Customer.Name,
                    Items = i.InvoiceItems.Select(it => new
                    {
                        it.Product.Name,
                        it.Quantity,
                        it.TotalPrice
                    }).ToList()
                })
                .FirstOrDefault();

            if (invoice == null)
            {
                Console.WriteLine("❌ Invoice not found.");
                return;
            }

            string fileName = $"Invoice_{invoice.InvoiceId}.txt";

            using (var writer = new StreamWriter(fileName))
            {
                writer.WriteLine($"=== Invoice #{invoice.InvoiceId} ===");
                writer.WriteLine($"Customer: {invoice.CustomerName}");
                writer.WriteLine($"Date: {invoice.Date}");
                writer.WriteLine("\nItems:");

                decimal grandTotal = 0;
                foreach (var item in invoice.Items)
                {
                    writer.WriteLine($"{item.Name} | Qty: {item.Quantity} | Price: {item.TotalPrice}");
                    grandTotal += item.TotalPrice;
                }

                writer.WriteLine("\n----------------------");
                writer.WriteLine($"TOTAL: {grandTotal}");
            }

            Console.WriteLine($"✅ Invoice exported to {fileName}");
        }

}
