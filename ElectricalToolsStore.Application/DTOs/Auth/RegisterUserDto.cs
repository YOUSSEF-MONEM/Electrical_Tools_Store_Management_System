using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.DTOs.Auth
{
    public class RegisterUserDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get;  set; } = string.Empty;
        public string Email { get;  set; } = string.Empty;
        public string Password { get;  set; } = string.Empty;
        public string PhoneNumber { get;  set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string Governorate { get;  set; } = string.Empty;
        public string City { get;  set; } = string.Empty;
        public string NeighborhoodOrVillage { get;  set; } = string.Empty;
        public string Street { get;  set; } = string.Empty;
        public string BuildingNumber { get;  set; } = string.Empty;
        public string? FloorNumber { get;  set; }      // ✅ optional
        public string? ApartmentNumber { get;  set; }  // ✅ optional
    }
}
