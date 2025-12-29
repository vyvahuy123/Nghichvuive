using Microsoft.EntityFrameworkCore;
using BE.Models;
using System;

namespace BE.SeedData
{
    public static class DatabaseSeed
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            SeedUserRole(modelBuilder);
            SeedUser(modelBuilder);
            SeedCategory(modelBuilder);
            SeedSupplier(modelBuilder);
            SeedProduct(modelBuilder);
            SeedInvoice(modelBuilder);
            SeedInvoiceDetail(modelBuilder);
        }

        #region UserRole
        private static void SeedUserRole(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { RoleId = 1, RoleName = "Admin" },
                new UserRole { RoleId = 2, RoleName = "Staff" },
                new UserRole { RoleId = 3, RoleName = "Customer" }
            );
        }
        #endregion

        #region User
        private static void SeedUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    Email = "admin@test.com",
                    PasswordHash = "123456", // demo
                    RoleId = 1,
                    Status = "active"
                },
                new User
                {
                    UserId = 2,
                    Username = "staff",
                    Email = "staff@test.com",
                    PasswordHash = "123456",
                    RoleId = 2,
                    Status = "active"
                }
            );
        }
        #endregion

        #region Category
        private static void SeedCategory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics",
                    Status = "active"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Laptop",
                    ParentCategoryId = 1,
                    Status = "active"
                }
            );
        }
        #endregion

        #region Supplier
        private static void SeedSupplier(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier
                {
                    SupplierId = 1,
                    SupplierName = "Dell Vietnam",
                    Email = "dell@vn.com",
                    Phone = "0909000001",
                    Status = "active"
                },
                new Supplier
                {
                    SupplierId = 2,
                    SupplierName = "Asus Vietnam",
                    Email = "asus@vn.com",
                    Phone = "0909000002",
                    Status = "active"
                }
            );
        }
        #endregion

        #region Product
        private static void SeedProduct(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    ProductName = "Dell XPS 13",
                    Sku = "DELL-XPS13",
                    Price = 30000000,
                    CostPrice = 25000000,
                    StockQuantity = 10,
                    CategoryId = 2,
                    SupplierId = 1,
                    Status = "active"
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Asus Zenbook",
                    Sku = "ASUS-ZB",
                    Price = 28000000,
                    CostPrice = 23000000,
                    StockQuantity = 15,
                    CategoryId = 2,
                    SupplierId = 2,
                    Status = "active"
                }
            );
        }
        #endregion

        #region Invoice
        private static void SeedInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>().HasData(
                new Invoice
                {
                    InvoiceId = 1,
                    InvoiceCode = "INV001",
                    UserId = 2,
                    TotalAmount = 58000000,
                    PaymentStatus = "paid",
                    OrderStatus = "completed"
                }
            );
        }
        #endregion

        #region InvoiceDetail
        private static void SeedInvoiceDetail(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceDetail>().HasData(
                new InvoiceDetail
                {
                    InvoiceDetailId = 1,
                    InvoiceId = 1,
                    ProductId = 1,
                    Quantity = 1,
                    UnitPrice = 30000000
                },
                new InvoiceDetail
                {
                    InvoiceDetailId = 2,
                    InvoiceId = 1,
                    ProductId = 2,
                    Quantity = 1,
                    UnitPrice = 28000000
                }
            );
        }
        #endregion
    }
}
