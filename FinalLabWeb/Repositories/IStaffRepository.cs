using System.Collections.Generic;
using FinalLabWeb.Models;

namespace FinalLabWeb.Repositories
{
    public interface IStaffRepository
    {
        IEnumerable<Staff> GetAll();
        Staff GetById(Guid id);
        void Add(Staff staff);
        
        // Thêm 2 method mới
        void Update(Staff staff);
        void Delete(Guid id);
        
    }
}
