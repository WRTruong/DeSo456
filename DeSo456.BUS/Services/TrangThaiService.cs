using System;
using System.Collections.Generic;
using System.Linq;
using DeSo456.DAL;
using DeSo456.DAL.Models;

namespace DeSo456.BUS.Services
{
    public class TrangThaiService : ITrangThaiService
    {
        private readonly Model1 _ctx;

        public TrangThaiService()
        {
            _ctx = new Model1();
        }

        public IEnumerable<TrangThai> GetAll()
        {
            return _ctx.TrangThai.OrderBy(t => t.MaTT).ToList();
        }

        public TrangThai GetById(int maTT)
        {
            return _ctx.TrangThai.Find(maTT);
        }

        public bool Add(TrangThai tt, out string message)
        {
            message = "";
            if (_ctx.TrangThai.Any(x => x.MaTT == tt.MaTT))
            {
                message = "Mã trạng thái đã tồn tại.";
                return false;
            }

            try
            {
                _ctx.TrangThai.Add(tt);
                _ctx.SaveChanges();
                message = "Thêm mới thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi khi thêm: " + ex.Message;
                return false;
            }
        }

        public bool Update(TrangThai tt, out string message)
        {
            message = "";
            var exist = _ctx.TrangThai.Find(tt.MaTT);
            if (exist == null)
            {
                message = "Không tìm thấy trạng thái.";
                return false;
            }

            try
            {
                exist.TenTT = tt.TenTT;
                _ctx.SaveChanges();
                message = "Cập nhật thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi khi cập nhật: " + ex.Message;
                return false;
            }
        }

        public bool Delete(int maTT, out string message)
        {
            message = "";
            var exist = _ctx.TrangThai.Find(maTT);
            if (exist == null)
            {
                message = "Không tìm thấy trạng thái.";
                return false;
            }

            try
            {
                _ctx.TrangThai.Remove(exist);
                _ctx.SaveChanges();
                message = "Xóa thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi khi xóa: " + ex.Message;
                return false;
            }
        }
    }
}
