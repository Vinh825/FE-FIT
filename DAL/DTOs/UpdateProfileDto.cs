using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTOs
{
    public class UpdateProfileDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        // File ảnh upload (Chỉ dùng để hứng dữ liệu từ Form, không lưu vào DB)
        public IFormFile? AvatarImage { get; set; }
    }
}
