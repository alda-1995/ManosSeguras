using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Helpers
{
    public static class FileImageHelper
    {
        public static byte[]? ConvertImageToByte(IFormFile formFile)
        {
            if (formFile == null || formFile.Length == 0) return null;

            using (var memoryStream = new MemoryStream())
            {
                formFile.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }
    }
}
