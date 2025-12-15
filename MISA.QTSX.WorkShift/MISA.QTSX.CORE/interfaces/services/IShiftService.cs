using MISA.QTSX.CORE.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.QTSX.CORE.interfaces.services
{
    public interface IShiftService
    {
        List<Shift> GetShifts();
        List<Shift> GetShiftsPaging(int page, int pageSize);
        public List<Shift> GetListFilter(string keyword, int page, int pageSize);
        public int GetCountFilter(string keyword);
        int GetShiftsCount();
        Shift GetShift(Guid id);

        Shift Insert(Shift shift);

        Shift Update(Guid shiftId, Shift shift);

        void Delete(Guid shiftId);

        void ChangeShiftInactive(List<Shift> shifts, bool inactive);

        void DeleteShifts(List<Shift> shifts);
        
    }
}
