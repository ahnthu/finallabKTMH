using System;
using System.Collections.Generic;
using FinalLabWeb.Models;
using FinalLabWeb.Repositories;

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
    }
}
