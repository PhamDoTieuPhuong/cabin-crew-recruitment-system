using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CcrpmBackend.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public LocalFileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty");
            }

            // Tạo đường dẫn thư mục: wwwroot/uploads/{folderName}
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", folderName);
            
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // Tạo tên file độc nhất để tránh trùng lặp
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Trả về đường dẫn tương đối để lưu vào DB (ví dụ: /uploads/resumes/abc.pdf)
            return $"/uploads/{folderName}/{fileName}";
        }

        public void DeleteFile(string fileName, string folderName)
        {
            // Logic xóa file nếu cần (ví dụ khi xóa hồ sơ)
            var filePath = Path.Combine(_env.WebRootPath, "uploads", folderName, Path.GetFileName(fileName));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}