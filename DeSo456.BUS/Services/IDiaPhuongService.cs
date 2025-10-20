using System.Collections.Generic;
using DeSo456.DAL.Models; // namespace chứa qltinhhinhContext, DiaPhuong, TrangThai

namespace DeSo456.BUS
{
    public interface IDiaPhuongService
    {
        IEnumerable<DiaPhuong> GetAll(); // raw entities
        IEnumerable<dynamic> GetAllWithTrangThai(); // projection cho grid (MaDP, TenDP, SoCaNhiemMoi, TenTT)
        IEnumerable<TrangThai> GetAllTrangThai();
        DiaPhuong GetById(string maDp);
        bool Add(DiaPhuong dp, out string message);
        bool Update(DiaPhuong dp, out string message, out int oldMaTT);
        IEnumerable<dynamic> GetSortedByCases(bool descending);
        IEnumerable<dynamic> GetNonNormal(); // not "Bình thường"
    }
}
