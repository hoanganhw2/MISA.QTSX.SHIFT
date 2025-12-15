using MISA.QTSX.CORE.entities;
using MISA.QTSX.CORE.interfaces.repository;
using MISA.QTSX.CORE.interfaces.services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.QTSX.CORE.services
{
    public class ShiftService :IShiftService
    {
        private readonly IShiftRepository _shiftRepository;
        public ShiftService(IShiftRepository shiftRepository)
        {
            _shiftRepository = shiftRepository;
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy tất cả ca làm việc
        /// </summary>
        /// <returns>Danh sách tất cả ca làm việc</returns>
        public List<Shift> GetShifts()
        {
           var data = _shiftRepository.GetAll();
           return data;
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy số lượng ca làm việc để tính số trang
        /// </summary>
        /// <returns>Số lượng ca làm việc</returns>
        public int GetShiftsCount()
        {
            return _shiftRepository.GetToltalRecords();
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy ca làm việc theo trang
        /// </summary>
        /// <param name="page">Trang cần lấy</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <returns>Danh sách ca làm việc theo trang</returns>
        public List<Shift> GetShiftsPaging(int page, int pageSize)
        {
            return _shiftRepository.GetListPaging(page, pageSize);
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy ca làm việc theo trang và tìm kiếm
        /// </summary>
        /// <param name="keyword">Tu khoa tìm kiếm</param>
        /// <param name="page">Trang hiện tại</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <returns>Danh sách ca làm việc theo trang và tìm kiếm</returns>
        public List<Shift> GetListFilter(string keyword, int page, int pageSize)
        {
            return _shiftRepository.GetListFilter(keyword, page, pageSize);
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy tổng số bản ghi theo filter để tính số trang
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <returns>Tổng số bản ghi thỏa mãn điều kiện filter</returns>
        public int GetCountFilter(string keyword)
        {
            return _shiftRepository.GetCountFilter(keyword);
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy ca làm việc theo ID
        /// </summary>
        /// <param name="id">ID của ca làm việc cần lấy</param>
        /// <returns>Ca làm việc tương ứng với ID</returns>
        public Shift GetShift(Guid id)
        {
            return _shiftRepository.Get(id);
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Thêm ca làm việc
        /// </summary>
        /// <param name="shift">Ca làm việc cần thêm</param>
        /// <returns>Ca làm việc sau khi thêm</returns>
        public Shift Insert(Shift shift)
        {
            if (!_shiftRepository.CheckDuplicate(shift))
            {
                var data = _shiftRepository.Insert(shift);
                return data;
            }
            return null;
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Cập nhật ca làm việc
        /// </summary>
        /// <param name="shiftId">ID của ca làm việc cần cập nhật</param>
        /// <param name="shift">Ca làm việc cần cập nhật</param>
        /// <returns>Ca làm việc sau khi cập nhật</returns>
        public Shift Update(Guid shiftId, Shift shift)
        {
            var data = _shiftRepository.Update(shiftId, shift);
            return data;
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Xóa ca làm việc
        /// </summary>
        /// <param name="shiftId">ID của ca làm việc cần xóa</param>
        public void Delete(Guid shiftId)
        {
           _shiftRepository.Delete(shiftId); 
        }

        ///CreateBy Phi Hoang Anh
        /// <summary>
        ///Cập nhật  inactive : trạng thái sử dụng của một danh sách ca làm việc
        /// </summary>
        /// <param name="shifts">danh sách ca làm việc cần cập nhật lại trạng thái</param>
        /// <param name="inactive">trạng thái sửa cho toàn bộ ca làm việc (true : đang sử dụng , false : ngưng sử dụng)</param>
        public void ChangeShiftInactive(List<Shift> shifts,bool intactive)
        {
            foreach(var shift in shifts)
            {

                // cập nhật lại inactive
                shift.Inactive = intactive;
                _shiftRepository.Update(shift.ShiftId, shift);

            }
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Xóa một nhiều ca làm việc
        /// </summary>
        /// <param name="shifts">Các ca làm việc muốn xóa</param>
        public void DeleteShifts(List<Shift> shifts)
        {
            foreach (var shift in shifts)
            {
               var kq = _shiftRepository.Delete(shift.ShiftId);
            }
        }

        
    }
}
