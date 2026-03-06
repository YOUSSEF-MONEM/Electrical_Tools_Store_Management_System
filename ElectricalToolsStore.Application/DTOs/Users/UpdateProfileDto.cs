using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Users
{
    // ✅ متطابقة مع Address.Create بتاعتك
    public class UpdateProfileDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // ── Address fields — نفس Parameters الـ Address.Create ──
        public string Governorate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string NeighborhoodOrVillage { get; set; } = string.Empty; // ✅ موجود في Address بتاعتك
        public string Street { get; set; } = string.Empty;
        public string BuildingNumber { get; set; } = string.Empty;
        public string? FloorNumber { get; set; }   // ✅ optional
        public string? ApartmentNumber { get; set; }   // ✅ optional
    }
}
