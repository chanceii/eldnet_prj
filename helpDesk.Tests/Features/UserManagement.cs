namespace helpDesk.Tests.Features;

[TestFixture]
public class UserManagementTests : BaseTest
{
    [Test]
    public async Task TC01_CreateUser_ValidData()
    {
        var email = TestData.Unique("jdelacruz") + "@company.test";

        await UserForm.CreateAsync("Juan Dela Cruz", email, "Finance");

        await Expect(Page).ToHaveURLAsync(new Regex("/Users$"));
        await UsersList.SearchAsync(email);
        await Expect(UsersList.RowFor(email)).ToContainTextAsync("Juan Dela Cruz");
        await Expect(UsersList.RowFor(email)).ToContainTextAsync("Finance");
    }

    [Test]
    public async Task TC02_CreateUser_MissingEmail()
    {
        var name = TestData.Unique("NoEmail");

        await UserForm.CreateAsync(name, "", "Finance");

        await Expect(UserForm.EmailError).ToContainTextAsync("required");
        await UsersList.SearchAsync(name);
        await Expect(UsersList.RowFor(name)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC03_CreateUser_DuplicateEmail()
    {
        var email = TestData.Unique("dup") + "@company.test";
        await UserForm.CreateAsync("Juan Dela Cruz", email, "Finance");

        await UserForm.CreateAsync("Juan Dela Cruz", email, "Finance");

        await Expect(UserForm.EmailError).ToContainTextAsync("already exists");
        await UsersList.SearchAsync(email);
        await Expect(UsersList.RowFor(email)).ToHaveCountAsync(1);
    }
    [Test]
    public async Task TC04_UpdateUserDepartment()
    {
        var email = TestData.Unique("edit") + "@company.test";
        await UserForm.CreateAsync("Juan Dela Cruz", email, "Finance");
        await UsersList.SearchAsync(email);

        await UsersList.ClickEditAsync(email);
        await UserForm.ChangeDepartmentAsync("Accounting");

        await UsersList.SearchAsync(email);
        await Expect(UsersList.RowFor(email)).ToContainTextAsync("Accounting");
        await Expect(UsersList.RowFor(email)).Not.ToContainTextAsync("Finance");
    }

    [Test]
    public async Task TC05_UsersWithOpenTickets_Listed()
    {
        var openA = await CreateRequesterAsync();
        var openB = await CreateRequesterAsync();
        var closedOnly = await CreateRequesterAsync();
        await CreateTicketAsync(TestData.Unique("A"), requester: openA);
        await CreateTicketAsync(TestData.Unique("B"), requester: openB);
        var id = await CreateTicketAsync(TestData.Unique("C"), requester: closedOnly);
        await CloseTicketAsync(id);

        await UsersList.OpenAssistanceViewAsync();

        await Expect(UsersList.RowFor(openA)).ToHaveCountAsync(1);
        await Expect(UsersList.RowFor(openB)).ToHaveCountAsync(1);
        await Expect(UsersList.RowFor(closedOnly)).ToHaveCountAsync(0);
    }

}