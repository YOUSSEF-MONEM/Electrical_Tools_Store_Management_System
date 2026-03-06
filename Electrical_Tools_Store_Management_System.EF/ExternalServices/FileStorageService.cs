using ElectricalToolsStore.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using ElectricalToolsStore.Core.Interfaces;
using Microsoft.AspNetCore.Hosting;


namespace ElectricalToolsStore.Infrastructure.ExternalServices
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        // الـ Extensions المسموح بيها
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        // أقصى حجم = 2MB
        private const long MaxFileSizeBytes = 2 * 1024 * 1024;

        public FileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        // ══ SaveFileAsync ══════════════════════════════════
        public async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            // ── Validation ─────────────────────────────────
            if (file is null || file.Length == 0)
                throw new DomainException("الملف فارغ أو غير موجود");

            if (file.Length > MaxFileSizeBytes)
                throw new DomainException("حجم الملف لا يتجاوز 2MB");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new DomainException("نوع الملف غير مسموح — jpg / png / webp فقط");

            // ── Build Path ─────────────────────────────────
            // WebRootPath = wwwroot
            // المسار النهائي: wwwroot/uploads/profiles/user_1_xxxx.jpg
            var folderPath = Path.Combine(_env.WebRootPath, folder);
            Directory.CreateDirectory(folderPath); // لو مش موجود ينشئه

            var fileName = $"{Guid.NewGuid()}{extension}"; // اسم عشوائي
            var fullPath = Path.Combine(folderPath, fileName);

            // ── Save ───────────────────────────────────────
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            // بنرجع الـ Relative URL عشان نحفظه في الـ DB
            // مثال: /uploads/profiles/xxxx.jpg
            return $"/{folder}/{fileName}".Replace("\\", "/");
        }

        // ══ DeleteFile ═════════════════════════════════════
        public void DeleteFile(string? relativePath)
        {
            // لو مفيش صورة قديمة نرجع على طول
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            var fullPath = Path.Combine(
                _env.WebRootPath,
                relativePath.TrimStart('/')
                            .Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
