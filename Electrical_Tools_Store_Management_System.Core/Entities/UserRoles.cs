using ElectricalToolsStore.Core.Enums;
using ElectricalToolsStore.Core.Exceptions;

namespace ElectricalToolsStore.Core.Entities
{
    public class UserRoles
    {
        // ══════════════════════════════════════════════════
        //                    Properties
        // ══════════════════════════════════════════════════
        public int UserId { get; private set; }
        public Roles Role { get; private set; }

        // Navigation Property
        public User User { get; private set; } = null!;

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private UserRoles() { }

        public static UserRoles Create(Roles role)
        {
            var userRoles = new UserRoles();
            userRoles.SetRole(role);
            return userRoles;
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        // ✅ FIX: بقت private — مش المفروض حد يغير الـ Role بعد ما اتنشأت
        private void SetRole(Roles role)
        {
            if (!Enum.IsDefined(typeof(Roles), role))
                throw new DomainException("الصلاحية غير صالحة");
            Role = role;
        }
    }
}
