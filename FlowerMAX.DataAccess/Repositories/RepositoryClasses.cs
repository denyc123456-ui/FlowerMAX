// =============================================
// FlowerMAX.DataAccess - Repository Classes
// CRUD операції для всіх сутностей
// =============================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlowerMAX.DataModels;

namespace FlowerMAX.DataAccess.Repositories
{
    // =============================================
    // CATEGORY REPOSITORY
    // =============================================

    public class CategoryRepository : BaseRepository
    {
        public CategoryRepository(DatabaseConnection db) : base(db) { }

        /// <summary>
        /// Отримати всі категорії
        /// </summary>
        public List<Category> GetAll()
        {
            var categories = new List<Category>();

            try
            {
                string query = "SELECT CategoryID, CategoryName, Description, CreatedAt FROM Categories ORDER BY CategoryName";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = reader.GetInt32(0),
                            CategoryName = reader.GetString(1),
                            Description = SqlCommandHelper.GetValue<string>(reader, "Description"),
                            CreatedAt = reader.GetDateTime(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAll));
                throw;
            }

            return categories;
        }

        /// <summary>
        /// Отримати категорію за ID
        /// </summary>
        public Category GetById(int categoryId)
        {
            try
            {
                string query = "SELECT CategoryID, CategoryName, Description, CreatedAt FROM Categories WHERE CategoryID = @CategoryID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Category
                            {
                                CategoryID = reader.GetInt32(0),
                                CategoryName = reader.GetString(1),
                                Description = SqlCommandHelper.GetValue<string>(reader, "Description"),
                                CreatedAt = reader.GetDateTime(3)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetById));
                throw;
            }

            return null;
        }

        /// <summary>
        /// Створити нову категорію
        /// </summary>
        public int Create(Category category)
        {
            try
            {
                string query = @"
                    INSERT INTO Categories (CategoryName, Description)
                    VALUES (@CategoryName, @Description);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    cmd.Parameters.AddWithValue("@Description", (object)category.Description ?? DBNull.Value);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Create));
                throw;
            }
        }

        /// <summary>
        /// Оновити категорію
        /// </summary>
        public bool Update(Category category)
        {
            try
            {
                string query = @"
                    UPDATE Categories 
                    SET CategoryName = @CategoryName,
                        Description = @Description
                    WHERE CategoryID = @CategoryID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@CategoryID", category.CategoryID);
                    cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    cmd.Parameters.AddWithValue("@Description", (object)category.Description ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Update));
                throw;
            }
        }

        /// <summary>
        /// Видалити категорію
        /// </summary>
        public bool Delete(int categoryId)
        {
            try
            {
                string query = "DELETE FROM Categories WHERE CategoryID = @CategoryID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Delete));
                throw;
            }
        }
    }

    // =============================================
    // PRODUCT REPOSITORY
    // =============================================

    public class ProductRepository : BaseRepository
    {
        public ProductRepository(DatabaseConnection db) : base(db) { }

        public List<Product> GetAll()
        {
            var products = new List<Product>();

            try
            {
                string query = @"
                    SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName,
                           p.Description, p.BasePrice, p.SKU, p.IsActive, 
                           p.CreatedAt, p.UpdatedAt
                    FROM Products p
                    INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                    ORDER BY p.ProductName";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAll));
                throw;
            }

            return products;
        }

        public Product GetById(int productId)
        {
            try
            {
                string query = @"
                    SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName,
                           p.Description, p.BasePrice, p.SKU, p.IsActive, 
                           p.CreatedAt, p.UpdatedAt
                    FROM Products p
                    INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                    WHERE p.ProductID = @ProductID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapProduct(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetById));
                throw;
            }

            return null;
        }

        public int Create(Product product)
        {
            try
            {
                string query = @"
                    INSERT INTO Products (ProductName, CategoryID, Description, BasePrice, SKU, IsActive)
                    VALUES (@ProductName, @CategoryID, @Description, @BasePrice, @SKU, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    cmd.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BasePrice", product.BasePrice);
                    cmd.Parameters.AddWithValue("@SKU", product.SKU);
                    cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Create));
                throw;
            }
        }

        public bool Update(Product product)
        {
            try
            {
                string query = @"
                    UPDATE Products 
                    SET ProductName = @ProductName,
                        CategoryID = @CategoryID,
                        Description = @Description,
                        BasePrice = @BasePrice,
                        SKU = @SKU,
                        IsActive = @IsActive,
                        UpdatedAt = GETDATE()
                    WHERE ProductID = @ProductID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    cmd.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BasePrice", product.BasePrice);
                    cmd.Parameters.AddWithValue("@SKU", product.SKU);
                    cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Update));
                throw;
            }
        }

        public bool Delete(int productId)
        {
            try
            {
                string query = "DELETE FROM Products WHERE ProductID = @ProductID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Delete));
                throw;
            }
        }

        private Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductID = reader.GetInt32(0),
                ProductName = reader.GetString(1),
                CategoryID = reader.GetInt32(2),
                CategoryName = reader.GetString(3),
                Description = SqlCommandHelper.GetValue<string>(reader, "Description"),
                BasePrice = reader.GetDecimal(5),
                SKU = reader.GetString(6),
                IsActive = reader.GetBoolean(7),
                CreatedAt = reader.GetDateTime(8),
                UpdatedAt = reader.GetDateTime(9)
            };
        }
    }

    // =============================================
    // PRODUCT ITEM REPOSITORY
    // =============================================

    public class ProductItemRepository : BaseRepository
    {
        public ProductItemRepository(DatabaseConnection db) : base(db) { }

        public List<ProductItem> GetAll()
        {
            var items = new List<ProductItem>();

            try
            {
                string query = @"
                    SELECT * FROM vw_ProductItemsDetailed
                    ORDER BY ProductName, ColorName, SizeName";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapProductItem(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAll));
                throw;
            }

            return items;
        }

        public ProductItem GetById(int productItemId)
        {
            try
            {
                string query = @"
                    SELECT * FROM vw_ProductItemsDetailed
                    WHERE ProductItemID = @ProductItemID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductItemID", productItemId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapProductItem(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetById));
                throw;
            }

            return null;
        }

        public List<ProductItem> GetAvailable()
        {
            var items = new List<ProductItem>();

            try
            {
                string query = @"
                    SELECT * FROM vw_ProductItemsDetailed
                    WHERE AvailableQuantity > 0 AND IsActive = 1
                    ORDER BY ProductName, ColorName, SizeName";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapProductItem(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAvailable));
                throw;
            }

            return items;
        }

        public int Create(ProductItem item)
        {
            try
            {
                string query = @"
                    INSERT INTO ProductItems (ProductID, ColorID, SizeID, PrintID, Price, Quantity, IsActive)
                    VALUES (@ProductID, @ColorID, @SizeID, @PrintID, @Price, @Quantity, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                    cmd.Parameters.AddWithValue("@ColorID", item.ColorID);
                    cmd.Parameters.AddWithValue("@SizeID", item.SizeID);
                    cmd.Parameters.AddWithValue("@PrintID", item.PrintID);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Create));
                throw;
            }
        }

        public bool Update(ProductItem item)
        {
            try
            {
                string query = @"
                    UPDATE ProductItems 
                    SET Price = @Price,
                        Quantity = @Quantity,
                        IsActive = @IsActive,
                        UpdatedAt = GETDATE()
                    WHERE ProductItemID = @ProductItemID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductItemID", item.ProductItemID);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Update));
                throw;
            }
        }

        public bool Delete(int productItemId)
        {
            try
            {
                // Soft delete - встановлюємо IsActive = 0
                string query = @"
                    UPDATE ProductItems 
                    SET IsActive = 0, UpdatedAt = GETDATE()
                    WHERE ProductItemID = @ProductItemID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ProductItemID", productItemId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Delete));
                throw;
            }
        }

        private ProductItem MapProductItem(SqlDataReader reader)
        {
            return new ProductItem
            {
                ProductItemID = SqlCommandHelper.GetValue<int>(reader, "ProductItemID"),
                SKU = SqlCommandHelper.GetValue<string>(reader, "SKU"),
                ProductName = SqlCommandHelper.GetValue<string>(reader, "ProductName"),
                ColorName = SqlCommandHelper.GetValue<string>(reader, "ColorName"),
                SizeName = SqlCommandHelper.GetValue<string>(reader, "SizeName"),
                PrintName = SqlCommandHelper.GetValue<string>(reader, "PrintName"),
                Price = SqlCommandHelper.GetValue<decimal>(reader, "Price"),
                Quantity = SqlCommandHelper.GetValue<int>(reader, "Quantity"),
                ReservedQuantity = SqlCommandHelper.GetValue<int>(reader, "ReservedQuantity"),
                IsActive = SqlCommandHelper.GetValue<bool>(reader, "IsActive"),
                CreatedAt = SqlCommandHelper.GetValue<DateTime>(reader, "CreatedAt")
            };
        }
    }
}