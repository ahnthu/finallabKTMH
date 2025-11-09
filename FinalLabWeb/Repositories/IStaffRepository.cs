using System.Collections.Generic;
using FinalLabWeb.Models;

namespace FinalLabWeb.Repositories
{
    public interface IStaffRepository
    {
        IEnumerable<Staff> GetAll();
        Staff GetById(Guid id);
        void Add(Staff staff);
    }
}
