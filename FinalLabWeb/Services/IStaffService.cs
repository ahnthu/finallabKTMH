using System;
using System.Collections.Generic;
using FinalLabWeb.Models;

namespace FinalLabWeb.Services
{
    public interface IStaffService
    {
        IEnumerable<Staff> GetAll();
        Staff GetById(Guid id);
        void Create(Staff staff);
        // Thêm
        void Update(Staff staff);
        void Delete(Guid id);
    }
}
