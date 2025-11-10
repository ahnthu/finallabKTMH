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
            StaffId = "NV01",
            Name = "Nguyen Van Mot",
            Email = "nguyenvanmot@gmail.com.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        });

        var newStaff = new Staff
        {
            StaffId = "NV01", // trùng
            Name = "Nguyen Van Mot Trung",
            Email = "nguyenvanmottrung@gmail.com",
            Phone = "0912345679",
            StartDate = new DateTime(2022, 1, 2)
        };

        Action act = () => service.Create(newStaff);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void GetAll_ReturnsItems()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        service.Create(new Staff
        {
            StaffId = "NV03",
            Name = "Nguyen Thi Ba",
            Email = "nguyenthiba@example.com",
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
            StaffId = "NV04",
            Name = "Nguyen Van Tu",
            Email = "nguyenvantu@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };
        service.Create(s);

        var found = service.GetById(s.Id);
        found.Should().NotBeNull();
        found!.StaffId.Should().Be("NV04");
        found.Name.Should().Be("Nguyen Van Tu");
    }

    [Fact]
    public void Update_Existing_ShouldChangeFields()
    {
        var repo = new InMemoryStaffRepository();
        var service = new StaffService(repo);

        var s = new Staff
        {
            StaffId = "NV05",
            Name = "Nguyen Thi Nam",
            Email = "nguyenthinam@example.com",
            Phone = "0912345678",
            StartDate = new DateTime(2022, 1, 1)
        };
        service.Create(s);

        var updated = new Staff
        {
            Id = s.Id,
            StaffId = "NV05",
            Name = "Nguyen Thi Nam New",
            Email = "nguyenthinamnew@example.com",
            Phone = "0912345679",
            StartDate = new DateTime(2023, 1, 1)
        };

        service.Update(updated);

        var after = service.GetById(s.Id);
        after.Name.Should().Be("Nguyen Thi Nam New");
        after.Email.Should().Be("nguyenthinamnew@example.com");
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
            StaffId = "NV06",
            Name = "Nguyen Thi Sau",
            Email = "nguyenthisau@example.com",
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
            StaffId = "NV07",
            Name = "Nguyen Van Bay",
            Email = "nguyenvanbay@example.com",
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
    public void Email_DataAnnotation_ShouldValidate(string email, bool valid)
    {
        var model = new Staff
        {
            StaffId = "NV08",
            Name = "Nguyen Thi Tam",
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
    [InlineData("+84912345678", true)]
    [InlineData("0123456789", false)]   // đầu 01 không thuộc (3|5|7|8|9)
    [InlineData("091234567", false)]    // thiếu số
    [InlineData("a912345678", false)]   // chứa ký tự
    public void Phone_DataAnnotation_ShouldValidate(string phone, bool valid)
    {
        var model = new Staff
        {
            StaffId = "NV09",
            Name = "Nguyen Van Chin",
            Email = "nguyenvanchin@example.com",
            Phone = phone,
            StartDate = DateTime.Today
        };
        var results = new List<ValidationResult>();
        var ctx = new ValidationContext(model);
        var ok = Validator.TryValidateObject(model, ctx, results, validateAllProperties: true);

        ok.Should().Be(valid);
    }
}