using System;
using System.Collections.Generic;
using System.Linq;
using DeSo456.DAL;
using DeSo456.DAL.Models;

namespace DeSo456.BUS.Services
{
    public class DiaPhuongService : IDiaPhuongService
    {
        // Thay bằng tên context thực tế do EF sinh ra (code-first from db)
        private readonly Model1 _ctx;

        public DiaPhuongService()
        {
            _ctx = new Model1();
        }

        public IEnumerable<DiaPhuong> GetAll()
        {
            return _ctx.DiaPhuong.ToList();
        }

        public IEnumerable<dynamic> GetAllWithTrangThai()
        {
            var q = from dp in _ctx.DiaPhuong
                    join tt in _ctx.TrangThai on dp.MaTT equals tt.MaTT
                    select new
                    {
                        MaDP = dp.MaDP,
                        TenDP = dp.TenDP,
                        SoCaNhiemMoi = dp.SoCaNhiemMoi,
                        MaTT = dp.MaTT,
                        TrangThai = tt.TenTT
                    };
            return q.ToList();
        }

        public IEnumerable<TrangThai> GetAllTrangThai()
        {
            return _ctx.TrangThai.OrderBy(t => t.MaTT).ToList();
        }

        public DiaPhuong GetById(string maDp)
        {
            return _ctx.DiaPhuong.Find(maDp);
        }

        public bool Add(DiaPhuong dp, out string message)
        {
            message = "";
            if (GetById(dp.MaDP) != null)
            {
                message = "Mã ĐP đã tồn tại.";
                return false;
            }

            try
            {
                _ctx.DiaPhuong.Add(dp);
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

        /// <summary>
        /// Update entity. Returns oldMaTT via out parameter (so caller can read old state).
        /// </summary>
        public bool Update(DiaPhuong dp, out string message, out int oldMaTT)
        {
            message = "";
            oldMaTT = -1;
            var exist = GetById(dp.MaDP);
            if (exist == null)
            {
                message = "Không tìm thấy thông tin địa phương";
                return false;
            }

            try
            {
                oldMaTT = exist.MaTT;

                // cập nhật các trường (MaDP là key)
                exist.TenDP = dp.TenDP;
                exist.SoCaNhiemMoi = dp.SoCaNhiemMoi;
                exist.MaTT = dp.MaTT;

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

        public IEnumerable<dynamic> GetSortedByCases(bool descending)
        {
            var q = from dp in _ctx.DiaPhuong
                    join tt in _ctx.TrangThai on dp.MaTT equals tt.MaTT
                    select new
                    {
                        MaDP = dp.MaDP,
                        TenDP = dp.TenDP,
                        SoCaNhiemMoi = dp.SoCaNhiemMoi,
                        MaTT = dp.MaTT,
                        TrangThai = tt.TenTT
                    };
            if (descending)
                return q.OrderByDescending(x => x.SoCaNhiemMoi).ToList();
            else
                return q.OrderBy(x => x.SoCaNhiemMoi).ToList();
        }

        public IEnumerable<dynamic> GetNonNormal()
        {
            // "Bình thường" là TenTT = 'Bình thường' — lọc theo tên
            var q = from dp in _ctx.DiaPhuong
                    join tt in _ctx.TrangThai on dp.MaTT equals tt.MaTT
                    where tt.TenTT != "Bình thường"
                    select new
                    {
                        MaDP = dp.MaDP,
                        TenDP = dp.TenDP,
                        SoCaNhiemMoi = dp.SoCaNhiemMoi,
                        MaTT = dp.MaTT,
                        TrangThai = tt.TenTT
                    };
            return q.ToList();
        }
    }
}
