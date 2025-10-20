using System.Collections.Generic;
using DeSo456.DAL.Models;

namespace DeSo456.BUS
{
    public interface ITrangThaiService
    {
        IEnumerable<TrangThai> GetAll();                // Lấy tất cả trạng thái
        TrangThai GetById(int maTT);                    // Lấy trạng thái bằng mã
        bool Add(TrangThai tt, out string message);     // (Nếu cần thêm)
        bool Update(TrangThai tt, out string message);  // (Nếu cần sửa)
        bool Delete(int maTT, out string message);      // (nếu cần xóa)
    }
}
