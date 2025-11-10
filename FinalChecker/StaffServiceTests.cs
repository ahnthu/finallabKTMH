using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using FluentAssertions;
using FinalLabWeb.Models;
using FinalLabWeb.Repositories;
using FinalLabWeb.Services;
using Xunit;

public class StaffServiceTests
{
    [Fact]
    public void Create_DuplicateStaffId_Throws()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        service.Create(new Staff
        {
            StaffId = "NVX",
            Name = "A",
            Email = "a@b.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        });

        var newStaff = new Staff
        {
            StaffId = "NVX", // trùng
            Name = "B",
            Email = "b@b.com",
            Phone = "0912345679",
            StartDate = new DateTime(2022, 1, 2)
        };

        Action act = () => service.Create(newStaff);

        act.Should().Throw<ArgumentException>();
        // Nếu muốn khóa chặt message:
        // act.Should().Throw<ArgumentException>().WithMessage("StaffId must be unique.");
    }

    [Fact]
    public void GetAll_ReturnsItems()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        service.Create(new Staff
        {
            StaffId = "NVZ",
            Name = "Seed",
            Email = "seed@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        });

        var list = service.GetAll();
        list.Should().NotBeEmpty();
    }

    [Fact]
    public void GetById_Should_Return_Correct_Item()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        var s = new Staff
        {
            StaffId = "NVGET",
            Name = "Get Me",
            Email = "get@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };
        service.Create(s);

        var found = service.GetById(s.Id);
        found.Should().NotBeNull();
        found!.StaffId.Should().Be("NVGET");
        found!.Name.Should().Be("Get Me");
    }

    [Fact]
    public void Update_Existing_ShouldChangeFields()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        var s = new Staff
        {
            StaffId = "NV100",
            Name = "Old",
            Email = "old@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };
        service.Create(s);

        var updated = new Staff
        {
            Id = s.Id,
            StaffId = "NV100",
            Name = "New",
            Email = "new@example.com",
            Phone = "0912345679",
            StartDate = new DateTime(2023, 1, 1)
        };

        service.Update(updated);

        var after = service.GetById(s.Id);
        after.Name.Should().Be("New");
        after.Email.Should().Be("new@example.com");
        after.Phone.Should().Be("0912345679");
        after.StartDate.Should().Be(new DateTime(2023, 1, 1));
    }

    [Fact]
    public void Update_NonExisting_ShouldThrow()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        var ghost = new Staff
        {
            Id = Guid.NewGuid(),
            StaffId = "NV999",
            Name = "Ghost",
            Email = "ghost@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };

        Action act = () => service.Update(ghost);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Delete_Existing_ShouldRemove()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        var s = new Staff
        {
            StaffId = "NVDEL",
            Name = "Del",
            Email = "del@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };
        service.Create(s);

        service.Delete(s.Id);

        service.GetById(s.Id).Should().BeNull();
    }

    [Theory]
    [InlineData("good@example.com", true)]
    [InlineData("bad@", false)]
    [InlineData("bad@domain", false)]
    [InlineData("a+b@domain.co", true)]
    [InlineData("", false)]
    [InlineData(null, false)]

    public void Email_DataAnnotation_ShouldValidate(string email, bool valid)
    {
        var model = new Staff
        {
            StaffId = "NVA",
            Name = "A",
            Email = email,
            Phone = "0912345678",
            StartDate = DateTime.Today
        };
        var results = new List<ValidationResult>();
        var ctx = new ValidationContext(model);
        var ok = Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);

        ok.Should().Be(valid);
    }

    [Theory]
    [InlineData("0912345678", true)]
    [InlineData("555-5555-555", true)]
    [InlineData("+48 504 203 260", true)]
    [InlineData("+48 (12) 504 203", true)]
    [InlineData("+48 (12) 504-203", true)]
    [InlineData("+48(12)50420326", true)]
    [InlineData("+84912345678", true)]
    [InlineData("a912345678", false)]
    [InlineData("+48 504 203 260@@", false)]
    [InlineData("+48.504.203.260", false)]
    [InlineData("+55(123) 456-78-90-", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Phone_DataAnnotation_ShouldValidate(string phone, bool valid)
    {
        var model = new Staff
        {
            StaffId = "NVB",
            Name = "B",
            Email = "test@example.com",
            Phone = phone,
            StartDate = DateTime.Today
        };
        var results = new List<ValidationResult>();
        var ctx = new ValidationContext(model);
        var ok = Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);

        ok.Should().Be(valid);
    }
}