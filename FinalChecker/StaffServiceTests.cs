using System;
using Xunit;
using FinalLabWeb.Repositories;
using FinalLabWeb.Services;
using FinalLabWeb.Models;
using FluentAssertions;

public class StaffServiceTests
{
    [Fact]
    public void Create_DuplicateStaffId_Throws()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);
        var existing = new Staff{ StaffId="NVX", Name="A", Email="a@b.com", Phone="0912345678", StartDate=DateTime.Now };
        repo.Add(existing);

        var newStaff = new Staff{ StaffId="NVX", Name="B", Email="b@b.com", Phone="0912345679", StartDate=DateTime.Now };

        Action act = () => service.Create(newStaff);

        act.Should().Throw<ArgumentException>().WithMessage("StaffId must be unique.");
    }

    [Fact]
    public void GetAll_ReturnsItems()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);
        var list = service.GetAll();
        list.Should().NotBeEmpty();
    }
}
