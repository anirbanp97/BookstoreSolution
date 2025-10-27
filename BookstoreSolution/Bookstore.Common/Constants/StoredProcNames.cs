using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Common.Constants
{
    /// <summary>
    /// Central place for all SQL Stored Procedure names.
    /// Keeps DAL code cleaner and avoids hardcoding.
    /// </summary>
    public static class StoredProcNames
    {
        // Book-related
        public const string SpGetBooks = "sp_GetBooks";
        public const string SpGetBookById = "sp_GetBookById";
        public const string SpAddBook = "sp_AddBook";
        public const string SpUpdateBook = "sp_UpdateBook";
        public const string SpDeleteBook = "sp_DeleteBook";
        public const string SpSearchBooks = "sp_SearchBooks";

        // User-related
        public const string SpGetUserByEmail = "sp_GetUserByEmail";
        public const string SpAddUser = "sp_AddUser";
        public const string SpAuthenticateUser = "sp_AuthenticateUser";

        // Cart-related
        public const string SpGetCartByUser = "sp_GetCartByUser";
        public const string SpAddCartItem = "sp_AddCartItem";
        public const string SpRemoveCartItem = "sp_RemoveCartItem";
        public const string SpClearCart = "sp_ClearCart";

        // Order-related
        public const string SpPlaceOrder = "sp_PlaceOrder";
        public const string SpAddOrderItem = "sp_AddOrderItem";
        public const string SpGetOrdersByUser = "sp_GetOrdersByUser";
        public const string SpGetOrderDetails = "sp_GetOrderDetails";
    }
}
