using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.Entities
{
    public class Invoice : IEntity
    {
        public int Id { get; private set; }
        public string InvoiceNumber { get; private set; } = string.Empty;
        public int OrderId { get; private set; }
        public int UserId { get; private set; }
        public decimal SubTotal { get; private set; }
        public decimal TaxAmount { get; private set; }  // 14%
        public decimal DiscountAmount { get; private set; }
        public decimal TotalAmount { get; private set; }
        public bool IsPaid { get; private set; } = false;
        public DateTime? PaidAt { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime IssuedAt { get; private set; }
        public string? Notes { get; private set; }

        // Relationships
        public Order Order { get; private set; } = null!;
        public User User { get; private set; } = null!;

        // Computed
        public bool IsOverdue => !IsPaid && DateTime.UtcNow > DueDate;

        // ══ EF Core Only ══
        private Invoice() { }

        // ✅ Factory Method بدل Constructor
        public static Invoice Create(
            int orderId,
            int userId,
            string invoiceNumber,
            decimal subTotal,
            decimal taxPercentage,   // ✅ بنمرر الـ % مش المبلغ — أوضح
            decimal discountAmount,
            DateTime dueDate,
            string? notes = null)
        {
            if (orderId <= 0)
                throw new DomainException("معرف الطلب غير صحيح");
            if (userId <= 0)
                throw new DomainException("معرف حساب الجملة غير صحيح");
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                throw new DomainException("رقم الفاتورة مطلوب");
            if (subTotal <= 0)
                throw new DomainException("إجمالي الفاتورة يجب أن يكون أكبر من صفر");
            if (taxPercentage < 0 || taxPercentage > 100)
                throw new DomainException("نسبة الضريبة يجب أن تكون بين 0 و 100");
            if (discountAmount < 0)
                throw new DomainException("الخصم لا يمكن أن يكون سالباً");
            if (dueDate <= DateTime.UtcNow)
                throw new DomainException("تاريخ الاستحقاق يجب أن يكون في المستقبل");

            var taxAmount = subTotal * (taxPercentage / 100);  // ✅ نحسبها هنا

            return new Invoice
            {
                OrderId = orderId,
                UserId = userId,
                InvoiceNumber = invoiceNumber,
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                DiscountAmount = discountAmount,
                TotalAmount = subTotal + taxAmount - discountAmount,
                DueDate = dueDate,
                IssuedAt = DateTime.UtcNow,
                Notes = notes?.Trim()
            };
        }

        // ══ Methods ═══════════════════════════════════════
        public void MarkAsPaid()
        {
            if (IsPaid)
                throw new DomainException("الفاتورة مدفوعة بالفعل");

            IsPaid = true;
            PaidAt = DateTime.UtcNow;
        }

        public void AddNote(string note)
        {
            if (string.IsNullOrWhiteSpace(note))
                throw new DomainException("الملاحظة لا يمكن أن تكون فارغة");
            Notes = note.Trim();
        }
    }
}
