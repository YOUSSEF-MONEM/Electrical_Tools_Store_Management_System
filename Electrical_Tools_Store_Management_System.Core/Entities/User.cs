using BCrypt.Net;
using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using System.Text.RegularExpressions;

namespace ElectricalToolsStore.Core.Entities
{
    public class User : IEntity
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════

        public int Id { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public Address Address { get; private set; } = null!;
        public DateOnly BirthDate { get; private set; }
        public string? ProfileImageUrl { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // ✅ FIX: IsActive حقل مستقل — مش مرتبط بالـ RefreshTokens
        public bool IsActive { get; private set; }

        private readonly List<UserRoles> _myRoles = new();
        public IReadOnlyCollection<UserRoles> MyRoles => _myRoles.AsReadOnly();

        private readonly List<Order> _orders = new();
        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

        private readonly List<RefreshToken> _refreshTokens = new();
        public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

        private readonly List<Invoice> _invoices = new();
        public IReadOnlyCollection<Invoice> Invoices => _invoices.AsReadOnly();

        public void AddInvoice(Invoice invoice) => _invoices.Add(invoice);

        public Cart? Cart { get; private set; }

        // ══════════════════════════════════════════════════
        //               Computed Properties
        // ══════════════════════════════════════════════════

        public int Age
        {
            get
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var age = today.Year - BirthDate.Year;
                if (BirthDate > today.AddYears(-age))
                    age--;
                return age;
            }
        }

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════

        private User() { }

        public static User Create(
            string firstName,
            string lastName,
            string email,
            string password,
            string phone,
            DateOnly birthDate,
            Address address)
        {
            var user = new User();

            user.SetFirstName(firstName);
            user.SetLastName(lastName);
            user.SetEmail(email);
            user.SetPassword(password);
            user.SetPhone(phone);
            user.SetBirthDate(birthDate);
            user.SetAddress(address);

            // أول Role دايماً Customer
            var role = UserRoles.Create(Roles.Customer);
            user._myRoles.Add(role);

            user.IsActive = true;           // ✅ جديد حساب = مفعل تلقائياً
            user.CreatedAt = DateTime.UtcNow;

            return user;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        public void Update(string firstName, string lastName, string phone, Address address)
        {
            SetFirstName(firstName);
            SetLastName(lastName);
            SetPhone(phone);
            SetAddress(address);
            MarkAsUpdated();
        }

        public bool VerifyPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("الباسورد مطلوب");
            return BCrypt.Net.BCrypt.Verify(password, Password);
        }

        public void ChangePassword(string currentPassword, string newPassword)
        {
            if (!VerifyPassword(currentPassword))
                throw new DomainException("كلمة المرور الحالية غير صحيحة");
            SetPassword(newPassword);
            MarkAsUpdated();
        }

        // ── Activate / Deactivate ─────────────────────────
        // ✅ FIX: منطق صح — IsActive حقل مستقل بيتحكم في حالة الحساب
        public void Activate()
        {
            if (IsActive)
                throw new DomainException("الحساب مفعل بالفعل");

            IsActive = true;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new DomainException("الحساب موقوف بالفعل");

            IsActive = false;

            // ✅ لما الحساب يتوقف نلغي كل الـ RefreshTokens عشان يتلوجاوت من كل الأجهزة
            foreach (var token in _refreshTokens.Where(t => t.IsActive))
                token.Revoke();

            MarkAsUpdated();
        }

        // ── Roles ─────────────────────────────────────────
        public void AddRole(Roles role)
        {
            if (_myRoles.Any(r => r.Role == role))
                throw new DomainException("هذا المستخدم لديه هذه الصلاحية بالفعل");

            var userRole = UserRoles.Create(role);
            _myRoles.Add(userRole);
            MarkAsUpdated();
        }

        public void RemoveRole(Roles role)
        {
            if (role == Roles.Customer)
                throw new DomainException("لا يمكن إزالة صلاحية العميل الأساسية");

            var userRole = _myRoles.FirstOrDefault(r => r.Role == role);
            if (userRole is null)
                throw new DomainException("هذا المستخدم لا يملك هذه الصلاحية");

            _myRoles.Remove(userRole);
            MarkAsUpdated();
        }

        // ── Profile Image ─────────────────────────────────
        public void SetProfileImage(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                ProfileImageUrl = null;
                MarkAsUpdated();
                return;
            }

            ProfileImageUrl = url.Trim();
            MarkAsUpdated();
        }

        public void RemoveProfileImage() => SetProfileImage(null);

        // ── Refresh Tokens ────────────────────────────────
        public void AddRefreshToken(RefreshToken token)
        {
            ArgumentNullException.ThrowIfNull(token);
            _refreshTokens.Add(token);
        }

        public void RevokeRefreshToken(string token)
        {
            var refreshToken = _refreshTokens.FirstOrDefault(t => t.Token == token);
            if (refreshToken is null)
                throw new DomainException("الـ Token غير موجود");

            refreshToken.Revoke();
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("الاسم الأول مطلوب");
            if (firstName.Length > 50)
                throw new DomainException("الاسم الأول لا يتجاوز 50 حرف");
            FirstName = firstName.Trim();
        }

        private void SetLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("الاسم الأخير مطلوب");
            if (lastName.Length > 50)
                throw new DomainException("الاسم الأخير لا يتجاوز 50 حرف");
            LastName = lastName.Trim();
        }

        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("الإيميل مطلوب");
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new DomainException("صيغة الإيميل غير صحيحة");
            Email = email.Trim().ToLowerInvariant();
        }

        private void SetPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("الباسورد مطلوب");
            if (password.Length < 8)
                throw new DomainException("الباسورد لازم يكون 8 أحرف على الأقل");
            Password = BCrypt.Net.BCrypt.HashPassword(password);
        }

        private void SetPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new DomainException("رقم الهاتف مطلوب");
            if (phone.Length != 11)
                throw new DomainException("رقم الهاتف يجب أن يكون 11 رقم");
            var validPrefixes = new[] { "010", "011", "012", "015" };
            if (!validPrefixes.Any(p => phone.StartsWith(p)))
                throw new DomainException("رقم الهاتف لازم يبدأ بـ 010 أو 011 أو 012 أو 015");
            Phone = phone;
        }

        private void SetBirthDate(DateOnly birthDate)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (birthDate >= today)
                throw new DomainException("تاريخ الميلاد غير صحيح");

            var age = today.Year - birthDate.Year;
            if (birthDate > today.AddYears(-age)) age--;

            if (age < 16)
                throw new DomainException("يجب أن يكون عمرك 16 سنة على الأقل");
            if (age > 100)
                throw new DomainException("تاريخ الميلاد غير صحيح");

            BirthDate = birthDate;
        }

        private void SetAddress(Address address)
        {
            ArgumentNullException.ThrowIfNull(address);
            Address = address;
        }

        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
    }
}