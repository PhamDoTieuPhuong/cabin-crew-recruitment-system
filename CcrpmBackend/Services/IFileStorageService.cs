using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace CcrpmBackend.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderName);
        void DeleteFile(string fileName, string folderName);
    }
}