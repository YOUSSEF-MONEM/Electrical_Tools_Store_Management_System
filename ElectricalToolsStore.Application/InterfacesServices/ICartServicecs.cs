using ElectricalToolsStore.Application.DTOs.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface ICartService
    {
        Task<CartDto> GetMyCartAsync(int userId);
        Task<CartDto> AddItemAsync(int userId, AddCartItemDto dto);
        Task<CartDto> UpdateItemQuantityAsync(int userId, int productId, UpdateCartItemDto dto);
        Task<CartDto> RemoveItemAsync(int userId, int productId);
        Task ClearCartAsync(int userId);
    }
}
