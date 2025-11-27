// =============================================
// FlowerMAX.DataAccess - Client & Order Repositories
// =============================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlowerMAX.DataModels;

namespace FlowerMAX.DataAccess.Repositories
{
    // =============================================
    // CLIENT REPOSITORY
    // =============================================

    public class ClientRepository : BaseRepository
    {
        public ClientRepository(DatabaseConnection db) : base(db) { }

        public List<Client> GetAll()
        {
            var clients = new List<Client>();

            try
            {
                string query = @"
                    SELECT ClientID, FirstName, LastName, Email, Phone, 
                           Address, City, PostalCode, RegistrationDate, IsActive
                    FROM Clients
                    WHERE IsActive = 1
                    ORDER BY LastName, FirstName";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(MapClient(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAll));
                throw;
            }

            return clients;
        }

        public Client GetById(int clientId)
        {
            try
            {
                string query = @"
                    SELECT ClientID, FirstName, LastName, Email, Phone, 
                           Address, City, PostalCode, RegistrationDate, IsActive
                    FROM Clients
                    WHERE ClientID = @ClientID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapClient(reader);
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

        public Client GetByEmail(string email)
        {
            try
            {
                string query = @"
                    SELECT ClientID, FirstName, LastName, Email, Phone, 
                           Address, City, PostalCode, RegistrationDate, IsActive
                    FROM Clients
                    WHERE Email = @Email";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapClient(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetByEmail));
                throw;
            }

            return null;
        }

        public int Create(Client client)
        {
            try
            {
                string query = @"
                    INSERT INTO Clients (FirstName, LastName, Email, Phone, Address, City, PostalCode, IsActive)
                    VALUES (@FirstName, @LastName, @Email, @Phone, @Address, @City, @PostalCode, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@FirstName", client.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", client.LastName);
                    cmd.Parameters.AddWithValue("@Email", client.Email);
                    cmd.Parameters.AddWithValue("@Phone", client.Phone);
                    cmd.Parameters.AddWithValue("@Address", (object)client.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", (object)client.City ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PostalCode", (object)client.PostalCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", client.IsActive);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Create));
                throw;
            }
        }

        public bool Update(Client client)
        {
            try
            {
                string query = @"
                    UPDATE Clients 
                    SET FirstName = @FirstName,
                        LastName = @LastName,
                        Email = @Email,
                        Phone = @Phone,
                        Address = @Address,
                        City = @City,
                        PostalCode = @PostalCode,
                        IsActive = @IsActive
                    WHERE ClientID = @ClientID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ClientID", client.ClientID);
                    cmd.Parameters.AddWithValue("@FirstName", client.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", client.LastName);
                    cmd.Parameters.AddWithValue("@Email", client.Email);
                    cmd.Parameters.AddWithValue("@Phone", client.Phone);
                    cmd.Parameters.AddWithValue("@Address", (object)client.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", (object)client.City ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PostalCode", (object)client.PostalCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", client.IsActive);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Update));
                throw;
            }
        }

        public bool Delete(int clientId)
        {
            try
            {
                // Soft delete
                string query = "UPDATE Clients SET IsActive = 0 WHERE ClientID = @ClientID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(Delete));
                throw;
            }
        }

        private Client MapClient(SqlDataReader reader)
        {
            return new Client
            {
                ClientID = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Address = SqlCommandHelper.GetValue<string>(reader, "Address"),
                City = SqlCommandHelper.GetValue<string>(reader, "City"),
                PostalCode = SqlCommandHelper.GetValue<string>(reader, "PostalCode"),
                RegistrationDate = reader.GetDateTime(8),
                IsActive = reader.GetBoolean(9)
            };
        }
    }

    // =============================================
    // ORDER REPOSITORY
    // =============================================

    public class OrderRepository : BaseRepository
    {
        public OrderRepository(DatabaseConnection db) : base(db) { }

        public List<Order> GetAll()
        {
            var orders = new List<Order>();

            try
            {
                string query = @"
                    SELECT * FROM vw_OrdersDetailed
                    ORDER BY OrderDate DESC";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapOrder(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetAll));
                throw;
            }

            return orders;
        }

        public Order GetById(int orderId)
        {
            try
            {
                string query = @"
                    SELECT * FROM vw_OrdersDetailed
                    WHERE OrderID = @OrderID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapOrder(reader);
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

        public List<Order> GetByClientId(int clientId)
        {
            var orders = new List<Order>();

            try
            {
                string query = @"
                    SELECT * FROM vw_OrdersDetailed
                    WHERE ClientID = @ClientID
                    ORDER BY OrderDate DESC";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(MapOrder(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetByClientId));
                throw;
            }

            return orders;
        }

        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            var details = new List<OrderDetail>();

            try
            {
                string query = @"
                    SELECT 
                        od.OrderDetailID,
                        od.OrderID,
                        od.ProductItemID,
                        od.Quantity,
                        od.UnitPrice,
                        od.Subtotal,
                        p.ProductName,
                        c.ColorName,
                        s.SizeName,
                        pr.PrintName
                    FROM OrderDetails od
                    INNER JOIN ProductItems pi ON od.ProductItemID = pi.ProductItemID
                    INNER JOIN Products p ON pi.ProductID = p.ProductID
                    INNER JOIN Colors c ON pi.ColorID = c.ColorID
                    INNER JOIN Sizes s ON pi.SizeID = s.SizeID
                    INNER JOIN Prints pr ON pi.PrintID = pr.PrintID
                    WHERE od.OrderID = @OrderID";

                using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            details.Add(new OrderDetail
                            {
                                OrderDetailID = reader.GetInt32(0),
                                OrderID = reader.GetInt32(1),
                                ProductItemID = reader.GetInt32(2),
                                Quantity = reader.GetInt32(3),
                                UnitPrice = reader.GetDecimal(4),
                                Subtotal = reader.GetDecimal(5),
                                ProductName = reader.GetString(6),
                                ColorName = reader.GetString(7),
                                SizeName = reader.GetString(8),
                                PrintName = reader.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(GetOrderDetails));
                throw;
            }

            return details;
        }

        /// <summary>
        /// Створити замовлення через SP
        /// </summary>
        public int CreateOrder(CreateOrderRequest request)
        {
            try
            {
                using (var cmd = SqlCommandHelper.CreateStoredProcedureCommand(_db.GetConnection(), "sp_CreateOrder"))
                {
                    cmd.Parameters.AddWithValue("@ClientID", request.ClientID);
                    cmd.Parameters.AddWithValue("@DeliveryAddress", request.DeliveryAddress);
                    cmd.Parameters.AddWithValue("@DeliveryCity", request.DeliveryCity);
                    cmd.Parameters.AddWithValue("@DeliveryPostalCode", (object)request.DeliveryPostalCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PaymentMethod", (object)request.PaymentMethod ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object)request.Notes ?? DBNull.Value);

                    var outputParam = SqlCommandHelper.AddOutputParameter(cmd, "@OrderID", SqlDbType.Int);

                    cmd.ExecuteNonQuery();

                    return (int)outputParam.Value;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(CreateOrder));
                throw;
            }
        }

        /// <summary>
        /// Додати товар до замовлення через SP
        /// </summary>
        public bool AddOrderItem(AddOrderItemRequest request)
        {
            try
            {
                using (var cmd = SqlCommandHelper.CreateStoredProcedureCommand(_db.GetConnection(), "sp_AddOrderItem"))
                {
                    cmd.Parameters.AddWithValue("@OrderID", request.OrderID);
                    cmd.Parameters.AddWithValue("@ProductItemID", request.ProductItemID);
                    cmd.Parameters.AddWithValue("@Quantity", request.Quantity);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(AddOrderItem));
                throw;
            }
        }

        /// <summary>
        /// Змінити статус замовлення через SP
        /// </summary>
        public bool UpdateOrderStatus(UpdateOrderStatusRequest request)
        {
            try
            {
                using (var cmd = SqlCommandHelper.CreateStoredProcedureCommand(_db.GetConnection(), "sp_UpdateOrderStatus"))
                {
                    cmd.Parameters.AddWithValue("@OrderID", request.OrderID);
                    cmd.Parameters.AddWithValue("@NewStatus", request.NewStatus);
                    cmd.Parameters.AddWithValue("@Notes", (object)request.Notes ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogError(ex, nameof(UpdateOrderStatus));
                throw;
            }
        }

        private Order MapOrder(SqlDataReader reader)
        {
            return new Order
            {
                OrderID = SqlCommandHelper.GetValue<int>(reader, "OrderID"),
                OrderNumber = SqlCommandHelper.GetValue<string>(reader, "OrderNumber"),
                OrderDate = SqlCommandHelper.GetValue<DateTime>(reader, "OrderDate"),
                Status = SqlCommandHelper.GetValue<string>(reader, "Status"),
                TotalAmount = SqlCommandHelper.GetValue<decimal>(reader, "TotalAmount"),
                ClientName = SqlCommandHelper.GetValue<string>(reader, "ClientName"),
                Email = SqlCommandHelper.GetValue<string>(reader, "Email"),
                Phone = SqlCommandHelper.GetValue<string>(reader, "Phone"),
                DeliveryAddress = SqlCommandHelper.GetValue<string>(reader, "DeliveryAddress"),
                DeliveryCity = SqlCommandHelper.GetValue<string>(reader, "DeliveryCity"),
                PaymentMethod = SqlCommandHelper.GetValue<string>(reader, "PaymentMethod"),
                PaymentStatus = SqlCommandHelper.GetValue<string>(reader, "PaymentStatus")
            };
        }
    }
}