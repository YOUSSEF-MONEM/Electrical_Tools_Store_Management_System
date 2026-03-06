using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Cart;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _uow;

        public CartService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ── GetMyCart ─────────────────────────────────────
        public async Task<CartDto> GetMyCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        // ── AddItem ───────────────────────────────────────
        public async Task<CartDto> AddItemAsync(int userId, AddCartItemDto dto)
        {
            var product = await _uow.Products.GetByIdAsync(dto.ProductId)
                ?? throw new NotFoundException("Product", dto.ProductId);

            if (!product.IsActive)
                throw new DomainException("هذا المنتج غير متاح حالياً");

            if (!product.IsInStock)
                throw new DomainException("هذا المنتج غير متوفر في المخزن");

            if (dto.Quantity > product.StockQuantity)
                throw new DomainException($"الكمية المطلوبة أكبر من المتاح ({product.StockQuantity})");

            var cart = await GetOrCreateCartAsync(userId);

            // ✅ Domain Logic في Cart — لو موجود يزود، لو لأ يضيف
            cart.AddItem(dto.ProductId, dto.Quantity, product.FinalPrice);

            await _uow.SaveChangesAsync();
            return MapToDto(cart);
        }

        // ── UpdateItemQuantity ────────────────────────────
        public async Task<CartDto> UpdateItemQuantityAsync(int userId, int productId, UpdateCartItemDto dto)
        {
            var cart = await GetCartOrThrowAsync(userId);

            var product = await _uow.Products.GetByIdAsync(productId)
                ?? throw new NotFoundException("Product", productId);

            if (dto.Quantity > product.StockQuantity)
                throw new DomainException($"الكمية المطلوبة أكبر من المتاح ({product.StockQuantity})");

            cart.UpdateItemQuantity(productId, dto.Quantity);

            await _uow.SaveChangesAsync();
            return MapToDto(cart);
        }

        // ── RemoveItem ────────────────────────────────────
        public async Task<CartDto> RemoveItemAsync(int userId, int productId)
        {
            var cart = await GetCartOrThrowAsync(userId);
            cart.RemoveItem(productId);
            await _uow.SaveChangesAsync();
            return MapToDto(cart);
        }

        // ── ClearCart ─────────────────────────────────────
        public async Task ClearCartAsync(int userId)
        {
            var cart = await GetCartOrThrowAsync(userId);
            cart.Clear();
            await _uow.SaveChangesAsync();
        }

        // ══ Private Helpers ═══════════════════════════════

        // لو الكارت مش موجودة — نعملها تلقائياً
        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _uow.Carts.GetCartWithItemsAsync(userId);
            if (cart is null)
            {
                cart = Cart.Create(userId);
                await _uow.Carts.AddAsync(cart);
                await _uow.SaveChangesAsync();
            }
            return cart;
        }

        // لو الكارت مش موجودة — throw
        private async Task<Cart> GetCartOrThrowAsync(int userId)
        {
            return await _uow.Carts.GetCartWithItemsAsync(userId)
                ?? throw new NotFoundException("الكارت غير موجودة");
        }

        // ══ Mapper ════════════════════════════════════════
        private static CartDto MapToDto(Cart cart) => new()
        {
            Id = cart.Id,
            TotalPrice = cart.TotalPrice,
            TotalItems = cart.TotalItems,
            Items = cart.Items.Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product?.Name ?? string.Empty,
                ImageUrl = ci.Product?.ProductImages
                                .FirstOrDefault(pi => pi.IsMain)?.ImageURL,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice,
                SubTotal = ci.SubTotal
            }).ToList()
        };
    }
}
