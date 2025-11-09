using System;
using System.Collections.Generic;
using FinalLabWeb.Models;
using FinalLabWeb.Repositories;
using System.Linq;

namespace FinalLabWeb.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _repo;

        public StaffService(IStaffRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Staff> GetAll() => _repo.GetAll();

        public Staff GetById(Guid id) => _repo.GetById(id);

        public void Create(Staff staff)
        {
            // business rule example: staffId must be unique
            foreach (var s in _repo.GetAll())
            {
                if (s.StaffId == staff.StaffId)
                    throw new ArgumentException("StaffId must be unique.");
            }

            _repo.Add(staff);
        }
        public void Update(Staff staff)
        {
            var existing = _repo.GetById(staff.Id);
            if (existing == null) throw new ArgumentException("Staff not found");
            _repo.Update(staff);
        }

        public void Delete(Guid id)
        {
            var existing = _repo.GetAll().FirstOrDefault(s => s.Id == id);
            if (existing != null)
                _repo.Delete(id); // gọi Delete trong repository
        }


    }
}
