using System;

namespace ElectricalToolsStore.Core.Entities
{
    public class RefreshToken
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════
        public int Id { get; private set; }
        public string Token { get; private set; } = string.Empty;
        public DateTime ExpiresOn { get; private set; }
        public DateTime CreatedOn { get; private set; }
        public DateTime? RevokedOn { get; private set; }

        // Foreign Key
        public int UserId { get; private set; }

        // Relationship
        public User User { get; private set; } = null!;

        // ══════════════════════════════════════════════════
        //               Computed Properties
        // ══════════════════════════════════════════════════
        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public bool IsActive => RevokedOn == null && !IsExpired;

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private RefreshToken() { }

        public static RefreshToken Create(string token, DateTime expiresOn)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("الـ Token لا يمكن أن يكون فارغاً");

            if (expiresOn <= DateTime.UtcNow)
                throw new ArgumentException("تاريخ انتهاء الـ Token يجب أن يكون في المستقبل");

            return new RefreshToken
            {
                Token = token,
                ExpiresOn = expiresOn,
                CreatedOn = DateTime.UtcNow
            };
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        public void Revoke()
        {
            // ✅ لو مش active أصلاً، مفيش داعي نعمل حاجة
            if (!IsActive)
                throw new InvalidOperationException("الـ Token منتهي أو محظور بالفعل");

            RevokedOn = DateTime.UtcNow;
        }
    }
}