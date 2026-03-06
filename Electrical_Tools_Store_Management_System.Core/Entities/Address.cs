using ElectricalToolsStore.Core.Exceptions;

namespace ElectricalToolsStore.Core.Entities
{
    public class Address
    {
        public string Governorate { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string NeighborhoodOrVillage { get; private set; } = string.Empty;
        public string Street { get; private set; } = string.Empty;
        public string BuildingNumber { get; private set; } = string.Empty;
        public string? FloorNumber { get; private set; }      // ✅ optional
        public string? ApartmentNumber { get; private set; }  // ✅ optional

        private Address() { }

        public static Address Create(
            string governorate,
            string city,
            string neighborhoodOrVillage,
            string street,
            string buildingNumber,
            string? floorNumber = null,
            string? apartmentNumber = null)
        {
            var address = new Address();
            address.SetGovernorate(governorate);
            address.SetCity(city);
            address.SetNeighborhoodOrVillage(neighborhoodOrVillage);
            address.SetStreet(street);
            address.SetBuildingNumber(buildingNumber);
            address.SetFloorNumber(floorNumber);
            address.SetApartmentNumber(apartmentNumber);
            return address;
        }

        public void Update(
            string governorate,
            string city,
            string neighborhoodOrVillage,
            string street,
            string buildingNumber,
            string? floorNumber = null,
            string? apartmentNumber = null)
        {
            SetGovernorate(governorate);
            SetCity(city);
            SetNeighborhoodOrVillage(neighborhoodOrVillage);
            SetStreet(street);
            SetBuildingNumber(buildingNumber);
            SetFloorNumber(floorNumber);
            SetApartmentNumber(apartmentNumber);
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetGovernorate(string governorate)
        {
            if (string.IsNullOrWhiteSpace(governorate))
                throw new DomainException("اسم المحافظة مطلوب");
            if (governorate.Length > 100)
                throw new DomainException("اسم المحافظة لا يتجاوز 100 حرف");
            Governorate = governorate.Trim();
        }

        private void SetCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new DomainException("اسم المدينة مطلوب");
            if (city.Length > 100)
                throw new DomainException("اسم المدينة لا يتجاوز 100 حرف");
            City = city.Trim();
        }

        private void SetNeighborhoodOrVillage(string neighborhoodOrVillage)
        {
            if (string.IsNullOrWhiteSpace(neighborhoodOrVillage))
                throw new DomainException("اسم الحي أو القرية مطلوب");
            if (neighborhoodOrVillage.Length > 100)
                throw new DomainException("اسم الحي أو القرية لا يتجاوز 100 حرف");
            NeighborhoodOrVillage = neighborhoodOrVillage.Trim();
        }

        private void SetStreet(string street)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new DomainException("اسم الشارع مطلوب");
            if (street.Length > 200)
                throw new DomainException("اسم الشارع لا يتجاوز 200 حرف");
            Street = street.Trim();
        }

        private void SetBuildingNumber(string buildingNumber)
        {
            if (string.IsNullOrWhiteSpace(buildingNumber))
                throw new DomainException("رقم المبنى مطلوب");
            if (buildingNumber.Length > 10)
                throw new DomainException("رقم المبنى لا يتجاوز 10 أحرف");
            BuildingNumber = buildingNumber.Trim();
        }

        private void SetFloorNumber(string? floorNumber)
        {
            if (string.IsNullOrWhiteSpace(floorNumber))
            {
                FloorNumber = null;
                return;
            }
            if (floorNumber.Length > 10)
                throw new DomainException("رقم الطابق لا يتجاوز 10 أحرف");
            FloorNumber = floorNumber.Trim();
        }

        private void SetApartmentNumber(string? apartmentNumber)
        {
            if (string.IsNullOrWhiteSpace(apartmentNumber))
            {
                ApartmentNumber = null;
                return;
            }
            if (apartmentNumber.Length > 10)
                throw new DomainException("رقم الشقة لا يتجاوز 10 أحرف");
            ApartmentNumber = apartmentNumber.Trim();
        }
    }
}