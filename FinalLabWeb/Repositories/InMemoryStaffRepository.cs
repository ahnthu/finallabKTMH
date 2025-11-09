// using System;
// using System.Collections.Generic;
// using System.Linq;
// using FinalLabWeb.Models;

// namespace FinalLabWeb.Repositories
// {
//     public class InMemoryStaffRepository : IStaffRepository
//     {
//         private readonly List<Staff> _data = new();

//         public InMemoryStaffRepository()
//         {
//             // sample seed
//             _data.Add(new Staff{
//                 StaffId="NV001", Name="Nguyễn A", Email="a@example.com", Phone="0912345678", StartDate=DateTime.Parse("2022-01-01"), PhotoFileName=null
//             });
//         }

//         public IEnumerable<Staff> GetAll() => _data;

//         public Staff GetById(Guid id) => _data.FirstOrDefault(s => s.Id == id);

//         public void Add(Staff staff)
//         {
//             _data.Add(staff);
//         }

//         public void Update(Staff staff)
//         {
//             var existing = _data.FirstOrDefault(s => s.Id == staff.Id);
//             if (existing == null) throw new ArgumentException("Staff không tồn tại.");

//             existing.StaffId = staff.StaffId;
//             existing.Name = staff.Name;
//             existing.Email = staff.Email;
//             existing.Phone = staff.Phone;
//             existing.StartDate = staff.StartDate;
//             if (!string.IsNullOrEmpty(staff.PhotoFileName))
//                 existing.PhotoFileName = staff.PhotoFileName;
//         }

//         public void Delete(Guid id)
//         {
//             var existing = _data.FirstOrDefault(s => s.Id == id);
//             if (existing != null)
//                 _data.Remove(existing);
//         }

//     }
// }

using System;
using System.Collections.Generic;
using System.Linq;
using FinalLabWeb.Models;

namespace FinalLabWeb.Repositories
{
    public class InMemoryStaffRepository : IStaffRepository
    {
        private readonly List<Staff> _data = new();
        private readonly Guid _instanceId = Guid.NewGuid();


        public InMemoryStaffRepository()
        {
            Console.WriteLine($"Repo instance: {_instanceId}");
            if (!_data.Any())
            {
                _data.Add(new Staff{
                    StaffId="NV001", Name="Nguyễn A", Email="a@example.com",
                    Phone="0912345678", StartDate=DateTime.Parse("2022-01-01")
                });
            }
        }

        public IEnumerable<Staff> GetAll() => _data;

        public Staff GetById(Guid id) => _data.FirstOrDefault(s => s.Id == id);

        public void Add(Staff staff)
        {
            _data.Add(staff);
        }

        public void Update(Staff staff)
        {
            var existing = _data.FirstOrDefault(s => s.Id == staff.Id);
            if (existing == null) throw new ArgumentException("Staff không tồn tại.");

            existing.StaffId = staff.StaffId;
            existing.Name = staff.Name;
            existing.Email = staff.Email;
            existing.Phone = staff.Phone;
            existing.StartDate = staff.StartDate;
            if (!string.IsNullOrEmpty(staff.PhotoFileName))
                existing.PhotoFileName = staff.PhotoFileName;
        }

        public void Delete(Guid id)
        {
            var existing = _data.FirstOrDefault(s => s.Id == id);
            if (existing != null)
                _data.Remove(existing);
        }

    }
}
