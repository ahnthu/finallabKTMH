using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FinalLabWeb.Models;
using FinalLabWeb.Repositories;
using FinalLabWeb.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class StaffControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public StaffControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    // Tạo factory cô lập repo cho từng test (tránh share state do AddSingleton)
    private WebApplicationFactory<Program> CreateIsolatedFactory()
    {
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptors = services.Where(d => d.ServiceType == typeof(IStaffRepository)).ToList();
                foreach (var d in descriptors) services.Remove(d);
                services.AddSingleton<IStaffRepository, InMemoryStaffRepository>();
            });
        });
    }

    [Fact]
    public async Task Index_Should_Return_Ok_And_Html_Contains_Table()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient();

        var res = await client.GetAsync("/Staffs");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var html = await res.Content.ReadAsStringAsync();
        html.Should().Contain("<table");
        html.Should().Contain("Create New Staff");
    }

    [Fact]
    public async Task Details_Should_Return_200_For_Existing_And_404_For_Unknown()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient();

        // 404 cho id không tồn tại
        var notFound = await client.GetAsync($"/Staffs/Details/{Guid.NewGuid()}");
        notFound.StatusCode.Should().Be(HttpStatusCode.NotFound);

        // Seed 1 staff và test 200
        Staff s;
        using (var scope = isolated.Services.CreateScope())
        {
            var svc = scope.ServiceProvider.GetRequiredService<IStaffService>();
            s = new Staff
            {
                StaffId = "DT" + Guid.NewGuid().ToString("N")[..5],
                Name = "Detail User",
                Email = "detail@example.com",
                Phone = "0912345678",
                StartDate = new DateTime(2022, 1, 1)
            };
            svc.Create(s);
        }

        var ok = await client.GetAsync($"/Staffs/Details/{s.Id}");
        ok.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await ok.Content.ReadAsStringAsync();
        html.Should().Contain("Detail User");
        html.Should().Contain("detail@example.com");
    }

    [Fact]
    public async Task Create_Post_Valid_With_File_Should_Redirect_And_Show_In_Index()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Lấy anti-forgery token
        var token = await GetAntiforgeryTokenAsync(client, "/Staffs/Create");

        var form = new MultipartFormDataContent();
        form.Add(new StringContent(token), "__RequestVerificationToken");
        var newId = "NV" + Guid.NewGuid().ToString("N")[..5];
        form.Add(new StringContent(newId), "StaffId");
        form.Add(new StringContent("Tester"), "Name");
        form.Add(new StringContent("tester@example.com"), "Email");
        form.Add(new StringContent("0912345678"), "Phone");
        form.Add(new StringContent("2023-01-02"), "StartDate");

        var img = new ByteArrayContent(new byte[] { 1, 2, 3, 4 });
        img.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(img, "photo", "fake.png");

        var res = await client.PostAsync("/Staffs/Create", form);
        res.StatusCode.Should().Be(HttpStatusCode.Redirect);

        // Kiểm tra Index hiển thị bản ghi mới
        var follow = isolated.CreateClient();
        var index = await follow.GetStringAsync("/Staffs");
        index.Should().Contain("Tester");
        index.Should().Contain("tester@example.com");
    }

    [Fact]
    public async Task Create_Post_InvalidEmail_Should_Return_View_With_Error()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var token = await GetAntiforgeryTokenAsync(client, "/Staffs/Create");

        // Dùng multipart + gửi kèm 1 file ảnh giả để tránh lỗi "photo required"
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(token), "__RequestVerificationToken");
        form.Add(new StringContent("NVBAD"), "StaffId");
        form.Add(new StringContent("Bad Email"), "Name");
        form.Add(new StringContent("bad@"), "Email"); // sai regex
        form.Add(new StringContent("0912345678"), "Phone");
        form.Add(new StringContent("2023-01-02"), "StartDate");

        var img = new ByteArrayContent(new byte[] { 1, 2, 3 });
        img.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(img, "photo", "fake.png");

        var res = await client.PostAsync("/Staffs/Create", form);
        res.StatusCode.Should().Be(HttpStatusCode.OK); // trả lại View vì email sai

        var html = await res.Content.ReadAsStringAsync();
        // Decode để so sánh đúng dấu tiếng Việt
        var decoded = System.Net.WebUtility.HtmlDecode(html);
        decoded.Should().Contain("Email không hợp lệ.");
    }

    [Fact]
    public async Task Create_Post_DuplicateStaffId_Should_Return_View_With_Error()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Seed 1 staff có StaffId trùng
        using (var scope = isolated.Services.CreateScope())
        {
            var svc = scope.ServiceProvider.GetRequiredService<IStaffService>();
            svc.Create(new Staff
            {
                StaffId = "DUP001",
                Name = "Dup1",
                Email = "dup1@example.com",
                Phone = "0912345678",
                StartDate = new DateTime(2022, 1, 1)
            });
        }

        var token = await GetAntiforgeryTokenAsync(client, "/Staffs/Create");

        // Gửi multipart + file ảnh để ModelState.IsValid = true và đi vào service
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(token), "__RequestVerificationToken");
        form.Add(new StringContent("DUP001"), "StaffId"); // trùng
        form.Add(new StringContent("Dup2"), "Name");
        form.Add(new StringContent("dup2@example.com"), "Email");
        form.Add(new StringContent("0912345679"), "Phone");
        form.Add(new StringContent("2023-01-02"), "StartDate");

        var img = new ByteArrayContent(new byte[] { 5, 6, 7 });
        img.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(img, "photo", "fake.png");

        var res = await client.PostAsync("/Staffs/Create", form);
        res.StatusCode.Should().Be(HttpStatusCode.OK); // trả lại View vì StaffId trùng

        var html = await res.Content.ReadAsStringAsync();
        // Thông điệp từ service (ASCII) không cần decode, nhưng decode cũng không sao
        var decoded = System.Net.WebUtility.HtmlDecode(html);
        decoded.Should().Contain("StaffId must be unique.");
    }

    [Fact]
    public async Task Edit_Post_Should_Update_Staff()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Seed 1 staff
        Staff s;
        using (var scope = isolated.Services.CreateScope())
        {
            var svc = scope.ServiceProvider.GetRequiredService<IStaffService>();
            s = new Staff
            {
                StaffId = "ED" + Guid.NewGuid().ToString("N")[..6],
                Name = "Old",
                Email = "old@example.com",
                Phone = "0912345678",
                StartDate = new DateTime(2022, 1, 1)
            };
            svc.Create(s);
        }

        var token = await GetAntiforgeryTokenAsync(client, $"/Staffs/Edit/{s.Id}");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Id"] = s.Id.ToString(),
            ["StaffId"] = s.StaffId,
            ["Name"] = "New Name",
            ["Email"] = "new@example.com",
            ["Phone"] = "0912345679",
            ["StartDate"] = "2023-01-02"
        };

        var res = await client.PostAsync($"/Staffs/Edit/{s.Id}", new FormUrlEncodedContent(form));
        res.StatusCode.Should().Be(HttpStatusCode.Redirect);

        using var scope2 = isolated.Services.CreateScope();
        var svc2 = scope2.ServiceProvider.GetRequiredService<IStaffService>();
        var after = svc2.GetById(s.Id);

        after.Name.Should().Be("New Name");
        after.Email.Should().Be("new@example.com");
        after.Phone.Should().Be("0912345679");
        after.StartDate.ToString("yyyy-MM-dd").Should().Be("2023-01-02");
    }

    [Fact]
    public async Task Edit_Post_Without_New_Photo_Should_Keep_Old_Photo()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Seed có sẵn ảnh
        Staff s;
        using (var scope = isolated.Services.CreateScope())
        {
            var svc = scope.ServiceProvider.GetRequiredService<IStaffService>();
            s = new Staff
            {
                StaffId = "PH" + Guid.NewGuid().ToString("N")[..5],
                Name = "Photo User",
                Email = "photo@example.com",
                Phone = "0912345678",
                StartDate = new DateTime(2022, 1, 1),
                PhotoFileName = "/uploads/seed.png"
            };
            svc.Create(s);
        }

        var token = await GetAntiforgeryTokenAsync(client, $"/Staffs/Edit/{s.Id}");

        // POST không gửi file "photo" -> giữ ảnh cũ
        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Id"] = s.Id.ToString(),
            ["StaffId"] = s.StaffId,
            ["Name"] = "Photo User Updated",
            ["Email"] = "photo2@example.com",
            ["Phone"] = "0912345679",
            ["StartDate"] = "2023-02-02"
        };

        var res = await client.PostAsync($"/Staffs/Edit/{s.Id}", new FormUrlEncodedContent(form));
        res.StatusCode.Should().Be(HttpStatusCode.Redirect);

        using var scope2 = isolated.Services.CreateScope();
        var svc2 = scope2.ServiceProvider.GetRequiredService<IStaffService>();
        var after = svc2.GetById(s.Id);

        after.PhotoFileName.Should().Be("/uploads/seed.png");
        after.Name.Should().Be("Photo User Updated");
        after.Email.Should().Be("photo2@example.com");
    }

    [Fact]
    public async Task Delete_Post_Should_Remove_Staff()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        Staff s;
        using (var scope = isolated.Services.CreateScope())
        {
            var svc = scope.ServiceProvider.GetRequiredService<IStaffService>();
            s = new Staff
            {
                StaffId = "DL" + Guid.NewGuid().ToString("N")[..6],
                Name = "Del",
                Email = "del@example.com",
                Phone = "0912345678",
                StartDate = new DateTime(2022, 1, 1)
            };
            svc.Create(s);
        }

        var token = await GetAntiforgeryTokenAsync(client, $"/Staffs/Delete/{s.Id}");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Id"] = s.Id.ToString()
        };

        var res = await client.PostAsync($"/Staffs/Delete/{s.Id}", new FormUrlEncodedContent(form));
        res.StatusCode.Should().Be(HttpStatusCode.Redirect);

        using var scope2 = isolated.Services.CreateScope();
        var svc2 = scope2.ServiceProvider.GetRequiredService<IStaffService>();
        svc2.GetById(s.Id).Should().BeNull();
    }

    [Fact]
    public async Task Post_Without_AntiForgery_Should_Be_400()
    {
        var isolated = CreateIsolatedFactory();
        var client = isolated.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            // thiếu __RequestVerificationToken
            ["StaffId"] = "NVSX",
            ["Name"] = "X",
            ["Email"] = "x@example.com",
            ["Phone"] = "0912345678",
            ["StartDate"] = "2023-01-02"
        };

        var res = await client.PostAsync("/Staffs/Create", new FormUrlEncodedContent(form));
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private static async Task<string> GetAntiforgeryTokenAsync(HttpClient client, string getUrl)
    {
        var getRes = await client.GetAsync(getUrl);
        getRes.EnsureSuccessStatusCode();

        var html = await getRes.Content.ReadAsStringAsync();
        var match = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
        match.Success.Should().BeTrue("Anti-forgery token not found.");
        return match.Groups[1].Value;
    }
}