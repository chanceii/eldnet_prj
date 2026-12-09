using helpDesk.Test;
using Microsoft.Playwright;
using NUnit.Framework;

namespace helpDesk.Tests;

[TestFixture]
public class UserManagementTests : BaseTest
{
    [Test]
    public async Task TC01_CreateUser_ValidData()
    {
        var email = Helpers.Unique("jdelacruz") + "@company.test";

        await Page.CreateUserAsync("Juan Dela Cruz", email, "Finance");

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/Users$"));
        await Page.SearchUsersAsync(email);
        var row = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = email });
        await Expect(row).ToContainTextAsync("Juan Dela Cruz");
        await Expect(row).ToContainTextAsync("Finance");
    }

    [Test]
    public async Task TC02_CreateUser_MissingEmail()
    {
        var name = Helpers.Unique("NoEmail");

        await Page.CreateUserAsync(name, "", "Finance");

        await Expect(Page.Locator("span[data-valmsg-for='Email']")).ToContainTextAsync("required");
        await Page.SearchUsersAsync(name);
        await Expect(Page.GetByRole(AriaRole.Row).Filter(new() { HasText = name })).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC03_CreateUser_DuplicateEmail()
    {
        var email = Helpers.Unique("dup") + "@company.test";
        await Page.CreateUserAsync("Juan Dela Cruz", email, "Finance");

        await Page.CreateUserAsync("Juan Dela Cruz", email, "Finance");

        await Page.SearchUsersAsync(email);
        await Expect(Page.GetByRole(AriaRole.Row).Filter(new() { HasText = email })).ToHaveCountAsync(1);
    }
}