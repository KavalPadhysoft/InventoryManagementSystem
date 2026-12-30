using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Product configuration
            builder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.ProductCode)
                    .IsUnique();

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(p => p.PurchasePrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.SellingPrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.OpeningStock)
                    .HasPrecision(18, 3);

                entity.Property(p => p.MinimumStock)
                    .HasPrecision(18, 3);

                var seedDate = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc);

                entity.HasData(
                    // Food Items (CategoryId = 5)
                    new Product { ProductId = 101, ProductCode = "FD001", ProductName = "Basmati Rice 1kg", CategoryId = 5, Unit = "KG", PurchasePrice = 80m, SellingPrice = 110m, OpeningStock = 100m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 102, ProductCode = "FD002", ProductName = "Wheat Flour 5kg", CategoryId = 5, Unit = "KG", PurchasePrice = 180m, SellingPrice = 230m, OpeningStock = 50m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 103, ProductCode = "FD003", ProductName = "Sugar 1kg", CategoryId = 5, Unit = "KG", PurchasePrice = 40m, SellingPrice = 50m, OpeningStock = 100m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 104, ProductCode = "FD004", ProductName = "Cooking Oil 1L", CategoryId = 5, Unit = "LTR", PurchasePrice = 110m, SellingPrice = 140m, OpeningStock = 75m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 105, ProductCode = "FD005", ProductName = "Tea Powder 500g", CategoryId = 5, Unit = "PCS", PurchasePrice = 140m, SellingPrice = 180m, OpeningStock = 40m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },

                    // Accessories (CategoryId = 4)
                    new Product { ProductId = 106, ProductCode = "AC001", ProductName = "Leather Wallet", CategoryId = 4, Unit = "PCS", PurchasePrice = 250m, SellingPrice = 399m, OpeningStock = 30m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 107, ProductCode = "AC002", ProductName = "Men's Belt", CategoryId = 4, Unit = "PCS", PurchasePrice = 120m, SellingPrice = 199m, OpeningStock = 50m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 108, ProductCode = "AC003", ProductName = "Sunglasses", CategoryId = 4, Unit = "PCS", PurchasePrice = 300m, SellingPrice = 499m, OpeningStock = 25m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 109, ProductCode = "AC004", ProductName = "Wrist Watch", CategoryId = 4, Unit = "PCS", PurchasePrice = 650m, SellingPrice = 999m, OpeningStock = 20m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 110, ProductCode = "AC005", ProductName = "Backpack", CategoryId = 4, Unit = "PCS", PurchasePrice = 450m, SellingPrice = 699m, OpeningStock = 15m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },

                    // Clothing Apparel (CategoryId = 3)
                    new Product { ProductId = 111, ProductCode = "CL001", ProductName = "Men's T-Shirt", CategoryId = 3, Unit = "PCS", PurchasePrice = 180m, SellingPrice = 299m, OpeningStock = 50m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 112, ProductCode = "CL002", ProductName = "Men's Jeans", CategoryId = 3, Unit = "PCS", PurchasePrice = 550m, SellingPrice = 899m, OpeningStock = 30m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 113, ProductCode = "CL003", ProductName = "Women's Kurti", CategoryId = 3, Unit = "PCS", PurchasePrice = 350m, SellingPrice = 599m, OpeningStock = 25m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 114, ProductCode = "CL004", ProductName = "Men's Formal Shirt", CategoryId = 3, Unit = "PCS", PurchasePrice = 400m, SellingPrice = 699m, OpeningStock = 35m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 115, ProductCode = "CL005", ProductName = "Women's Leggings", CategoryId = 3, Unit = "PCS", PurchasePrice = 150m, SellingPrice = 249m, OpeningStock = 40m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },

                    // Electronics (CategoryId = 2)
                    new Product { ProductId = 116, ProductCode = "EL001", ProductName = "Wireless Mouse", CategoryId = 2, Unit = "PCS", PurchasePrice = 250m, SellingPrice = 399m, OpeningStock = 30m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 117, ProductCode = "EL002", ProductName = "USB Keyboard", CategoryId = 2, Unit = "PCS", PurchasePrice = 350m, SellingPrice = 549m, OpeningStock = 25m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 118, ProductCode = "EL003", ProductName = "Bluetooth Speaker", CategoryId = 2, Unit = "PCS", PurchasePrice = 700m, SellingPrice = 999m, OpeningStock = 20m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 119, ProductCode = "EL004", ProductName = "USB Cable", CategoryId = 2, Unit = "PCS", PurchasePrice = 80m, SellingPrice = 149m, OpeningStock = 100m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate },
                    new Product { ProductId = 120, ProductCode = "EL005", ProductName = "LED Bulb 9W", CategoryId = 2, Unit = "PCS", PurchasePrice = 60m, SellingPrice = 99m, OpeningStock = 75m, MinimumStock = 0m, IsActive = true, CreatedAt = seedDate }
                );
            });

            // Supplier configuration
            builder.Entity<Supplier>(entity =>
            {
                entity.HasIndex(s => s.SupplierCode)
                    .IsUnique();

                entity.Property(s => s.OpeningBalance)
                    .HasPrecision(18, 2);

                var supplierSeedDate = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc);

                entity.HasData(
                    new Supplier { SupplierId = 101, SupplierCode = "SUP001", SupplierName = "Shree Ganesh Food Traders", ContactPerson = "Rajesh Patel", MobileNumber = "9876543210", AlternateMobileNumber = null, Email = "ganesh@example.com", GSTNumber = null, Address = "12, APMC Market, Naroda", City = "Ahmedabad", State = "Gujarat", Pincode = "380001", OpeningBalance = 5000m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 102, SupplierCode = "SUP002", SupplierName = "Gujarat Agro Suppliers", ContactPerson = "Amit Shah", MobileNumber = "8765432109", AlternateMobileNumber = null, Email = "agro@example.com", GSTNumber = null, Address = "45, Grain Market, Varachha Road", City = "Surat", State = "Gujarat", Pincode = "395003", OpeningBalance = 2500m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 103, SupplierCode = "SUP003", SupplierName = "Fresh Mart Distributors", ContactPerson = "Kunal Mehta", MobileNumber = "7654321098", AlternateMobileNumber = null, Email = "freshmart@example.com", GSTNumber = null, Address = "8, Alkapuri Commercial Complex", City = "Vadodara", State = "Gujarat", Pincode = "390001", OpeningBalance = 0m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 104, SupplierCode = "SUP004", SupplierName = "Royal Accessories Hub", ContactPerson = "Jayesh Shah", MobileNumber = "6543210987", AlternateMobileNumber = null, Email = "royal@example.com", GSTNumber = null, Address = "204, CG Road Shopping Centre", City = "Ahmedabad", State = "Gujarat", Pincode = "380015", OpeningBalance = 1500m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 105, SupplierCode = "SUP005", SupplierName = "Fashion Point Wholesale", ContactPerson = "Hardik Patel", MobileNumber = "9876543211", AlternateMobileNumber = null, Email = "fashion@example.com", GSTNumber = null, Address = "31, Yagnik Road Market", City = "Rajkot", State = "Gujarat", Pincode = "360001", OpeningBalance = 3000m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 106, SupplierCode = "SUP006", SupplierName = "Style World Garments", ContactPerson = "Rahul Mehta", MobileNumber = "8765432110", AlternateMobileNumber = null, Email = "styleworld@example.com", GSTNumber = null, Address = "17, Navrangpura Textile Hub", City = "Ahmedabad", State = "Gujarat", Pincode = "380009", OpeningBalance = 2000m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 107, SupplierCode = "SUP007", SupplierName = "Shivam Textile Traders", ContactPerson = "Nilesh Patel", MobileNumber = "7654321099", AlternateMobileNumber = null, Email = "shivam@example.com", GSTNumber = null, Address = "105, Ring Road Textile Market", City = "Surat", State = "Gujarat", Pincode = "395007", OpeningBalance = 0m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 108, SupplierCode = "SUP008", SupplierName = "Prime Electronics", ContactPerson = "Dhruv Shah", MobileNumber = "6543210988", AlternateMobileNumber = null, Email = "prime@example.com", GSTNumber = null, Address = "9, Relief Road Electronics Plaza", City = "Ahmedabad", State = "Gujarat", Pincode = "380006", OpeningBalance = 4500m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 109, SupplierCode = "SUP009", SupplierName = "Techno World Distributors", ContactPerson = "Sagar Desai", MobileNumber = "9876543212", AlternateMobileNumber = null, Email = "techno@example.com", GSTNumber = null, Address = "22, Sector 11 Business Park", City = "Gandhinagar", State = "Gujarat", Pincode = "382010", OpeningBalance = 1000m, IsActive = true, CreatedAt = supplierSeedDate },
                    new Supplier { SupplierId = 110, SupplierCode = "SUP010", SupplierName = "Digital Electronics Hub", ContactPerson = "Manish Joshi", MobileNumber = "8765432111", AlternateMobileNumber = null, Email = "digital@example.com", GSTNumber = null, Address = "56, Race Course Road", City = "Vadodara", State = "Gujarat", Pincode = "390007", OpeningBalance = 0m, IsActive = true, CreatedAt = supplierSeedDate }
                );
            });

            // Customer configuration
            builder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c => c.CustomerCode)
                    .IsUnique();

                entity.Property(c => c.CreditLimit)
                    .HasPrecision(18, 2);

                entity.Property(c => c.OpeningBalance)
                    .HasPrecision(18, 2);

                var customerSeedDate = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc);

                entity.HasData(
                    new Customer { CustomerId = 101, CustomerCode = "CUS001", CustomerName = "Patel General Store", ContactPerson = "Ramesh Patel", MobileNumber = "9876501234", AlternateMobileNumber = null, Email = "patelstore@example.com", GSTNumber = null, Address = "14, Maninagar Main Road", City = "Ahmedabad", State = "Gujarat", Pincode = "380001", CreditLimit = 10000m, OpeningBalance = 1500m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 102, CustomerCode = "CUS002", CustomerName = "Shreeji Supermarket", ContactPerson = "Hitesh Shah", MobileNumber = "8765401234", AlternateMobileNumber = null, Email = "shreeji@example.com", GSTNumber = null, Address = "88, Adajan Gam Road", City = "Surat", State = "Gujarat", Pincode = "395003", CreditLimit = 15000m, OpeningBalance = 2000m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 103, CustomerCode = "CUS003", CustomerName = "Krishna Provision Store", ContactPerson = "Deepak Mehta", MobileNumber = "7654301234", AlternateMobileNumber = null, Email = "krishna@example.com", GSTNumber = null, Address = "5, Fatehgunj Circle", City = "Vadodara", State = "Gujarat", Pincode = "390001", CreditLimit = 8000m, OpeningBalance = 0m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 104, CustomerCode = "CUS004", CustomerName = "Royal Fashion Store", ContactPerson = "Chirag Shah", MobileNumber = "6543201234", AlternateMobileNumber = null, Email = "royalstore@example.com", GSTNumber = null, Address = "302, Satellite Road Plaza", City = "Ahmedabad", State = "Gujarat", Pincode = "380015", CreditLimit = 12000m, OpeningBalance = 500m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 105, CustomerCode = "CUS005", CustomerName = "Modern Clothing House", ContactPerson = "Paresh Patel", MobileNumber = "9876501235", AlternateMobileNumber = null, Email = "modern@example.com", GSTNumber = null, Address = "19, Dharmendra Road", City = "Rajkot", State = "Gujarat", Pincode = "360001", CreditLimit = 20000m, OpeningBalance = 3000m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 106, CustomerCode = "CUS006", CustomerName = "City Garments", ContactPerson = "Nitin Mehta", MobileNumber = "8765401235", AlternateMobileNumber = null, Email = "citygarments@example.com", GSTNumber = null, Address = "41, Law Garden Avenue", City = "Ahmedabad", State = "Gujarat", Pincode = "380009", CreditLimit = 10000m, OpeningBalance = 0m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 107, CustomerCode = "CUS007", CustomerName = "Fashion Avenue", ContactPerson = "Jignesh Patel", MobileNumber = "7654301235", AlternateMobileNumber = null, Email = "fashionavenue@example.com", GSTNumber = null, Address = "72, Ghod Dod Road", City = "Surat", State = "Gujarat", Pincode = "395007", CreditLimit = 15000m, OpeningBalance = 1000m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 108, CustomerCode = "CUS008", CustomerName = "Smart Tech Store", ContactPerson = "Akash Shah", MobileNumber = "6543201235", AlternateMobileNumber = null, Email = "smarttech@example.com", GSTNumber = null, Address = "11, Ellisbridge Tech Mall", City = "Ahmedabad", State = "Gujarat", Pincode = "380006", CreditLimit = 25000m, OpeningBalance = 5000m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 109, CustomerCode = "CUS009", CustomerName = "Digital Point", ContactPerson = "Bhavesh Desai", MobileNumber = "9876501236", AlternateMobileNumber = null, Email = "digitalpoint@example.com", GSTNumber = null, Address = "29, Sector 21 Market", City = "Gandhinagar", State = "Gujarat", Pincode = "382010", CreditLimit = 12000m, OpeningBalance = 0m, IsActive = true, CreatedAt = customerSeedDate },
                    new Customer { CustomerId = 110, CustomerCode = "CUS010", CustomerName = "Tech World Store", ContactPerson = "Karan Joshi", MobileNumber = "8765401236", AlternateMobileNumber = null, Email = "techworld@example.com", GSTNumber = null, Address = "63, Gotri Main Road", City = "Vadodara", State = "Gujarat", Pincode = "390007", CreditLimit = 18000m, OpeningBalance = 2500m, IsActive = true, CreatedAt = customerSeedDate }
                );
            });

            // Purchase configuration
            builder.Entity<Purchase>(entity =>
            {
                entity.HasIndex(p => p.PurchaseNumber).IsUnique();
                entity.HasIndex(p => p.PurchaseDate);
                entity.HasIndex(p => p.Status);

                entity.HasOne(p => p.Supplier)
                    .WithMany()
                    .HasForeignKey(p => p.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(p => p.SubTotal).HasPrecision(18, 2);
                entity.Property(p => p.DiscountAmount).HasPrecision(18, 2);
                entity.Property(p => p.TaxAmount).HasPrecision(18, 2);
                entity.Property(p => p.GrandTotal).HasPrecision(18, 2);
                entity.Property(p => p.PaidAmount).HasPrecision(18, 2);
                entity.Property(p => p.BalanceAmount).HasPrecision(18, 2);
            });

            builder.Entity<PurchaseDetail>(entity =>
            {
                entity.HasOne(d => d.Purchase)
                    .WithMany(p => p.PurchaseDetails)
                    .HasForeignKey(d => d.PurchaseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Product)
                    .WithMany()
                    .HasForeignKey(d => d.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(d => d.Quantity).HasPrecision(18, 3);
                entity.Property(d => d.PurchasePrice).HasPrecision(18, 2);
                entity.Property(d => d.DiscountAmount).HasPrecision(18, 2);
                entity.Property(d => d.TaxPercentage).HasPrecision(5, 2);
                entity.Property(d => d.TaxAmount).HasPrecision(18, 2);
                entity.Property(d => d.TotalAmount).HasPrecision(18, 2);
            });

            // Sale configuration
            builder.Entity<Sale>(entity =>
            {
                entity.HasIndex(s => s.InvoiceNumber).IsUnique();
                entity.HasIndex(s => s.SaleDate);
                entity.HasIndex(s => s.Status);

                entity.HasOne(s => s.Customer)
                    .WithMany()
                    .HasForeignKey(s => s.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(s => s.SubTotal).HasPrecision(18, 2);
                entity.Property(s => s.DiscountAmount).HasPrecision(18, 2);
                entity.Property(s => s.TaxAmount).HasPrecision(18, 2);
                entity.Property(s => s.GrandTotal).HasPrecision(18, 2);
                entity.Property(s => s.PaidAmount).HasPrecision(18, 2);
                entity.Property(s => s.BalanceAmount).HasPrecision(18, 2);
            });

            builder.Entity<SaleDetail>(entity =>
            {
                entity.HasOne(d => d.Sale)
                    .WithMany(s => s.SaleDetails)
                    .HasForeignKey(d => d.SaleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Product)
                    .WithMany()
                    .HasForeignKey(d => d.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(d => d.Quantity).HasPrecision(18, 3);
                entity.Property(d => d.SellingPrice).HasPrecision(18, 2);
                entity.Property(d => d.DiscountAmount).HasPrecision(18, 2);
                entity.Property(d => d.TaxPercentage).HasPrecision(5, 2);
                entity.Property(d => d.TaxAmount).HasPrecision(18, 2);
                entity.Property(d => d.TotalAmount).HasPrecision(18, 2);
            });

            // StockTransaction configuration
            builder.Entity<StockTransaction>(entity =>
            {
                entity.HasIndex(t => new { t.ProductId, t.TransactionDate });
                entity.HasIndex(t => new { t.TransactionType, t.ReferenceId });

                entity.HasOne(t => t.Product)
                    .WithMany()
                    .HasForeignKey(t => t.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(t => t.QuantityIn).HasPrecision(18, 3);
                entity.Property(t => t.QuantityOut).HasPrecision(18, 3);
                entity.Property(t => t.BalanceAfterTransaction).HasPrecision(18, 3);
            });
        }
    }
}
