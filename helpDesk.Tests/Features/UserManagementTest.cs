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
        var token = TestData.Unique("Assist");
        var openA = token + "A";
        var openB = token + "B";
        var closedOnly = token + "C";
        foreach (var name in new[] { openA, openB, closedOnly })
            await UserForm.CreateAsync(name, name + "@company.test", "IT");

        await CreateTicketAsync(TestData.Unique("A"), requester: openA);
        await CreateTicketAsync(TestData.Unique("B"), requester: openB);
        var id = await CreateTicketAsync(TestData.Unique("C"), requester: closedOnly);
        await CloseTicketAsync(id);

        await UsersList.OpenAssistanceViewAsync();
        await UsersList.SearchHereAsync(token);

        await Expect(UsersList.RowFor(openA)).ToHaveCountAsync(1);
        await Expect(UsersList.RowFor(openB)).ToHaveCountAsync(1);
        await Expect(UsersList.RowFor(closedOnly)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC05b_ActiveTicketsColumn_CountsOpenOnly()
    {
        var token = TestData.Unique("Count");
        var openUser = token + "Open";
        var closedUser = token + "Closed";
        await UserForm.CreateAsync(openUser, openUser + "@company.test", "IT");
        await UserForm.CreateAsync(closedUser, closedUser + "@company.test", "IT");

        await CreateTicketAsync(TestData.Unique("OpenTicket"), requester: openUser);
        var id = await CreateTicketAsync(TestData.Unique("ClosedTicket"), requester: closedUser);
        await CloseTicketAsync(id);

        await UsersList.SearchAsync(token);
        await Expect(UsersList.ActiveTicketsCellFor(openUser)).ToHaveTextAsync("1");
        await Expect(UsersList.ActiveTicketsCellFor(closedUser)).ToHaveTextAsync("0");
    }

}