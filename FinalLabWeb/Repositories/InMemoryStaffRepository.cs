using System;
using System.Collections.Generic;
using System.Linq;
using FinalLabWeb.Models;

namespace FinalLabWeb.Repositories
{
    public class InMemoryStaffRepository : IStaffRepository
    {
        private readonly List<Staff> _data = new();

        public InMemoryStaffRepository()
        {
            // sample seed
            _data.Add(new Staff{
                StaffId="NV001", Name="Nguyễn A", Email="a@example.com", Phone="0912345678", StartDate=DateTime.Parse("2022-01-01"), PhotoFileName=null
            });
        }

        public IEnumerable<Staff> GetAll() => _data;

        public Staff GetById(Guid id) => _data.FirstOrDefault(s => s.Id == id);

        public void Add(Staff staff)
        {
            _data.Add(staff);
        }
    }
}
