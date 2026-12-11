using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ToDo.Data.Context;
using ToDo.Models;
using ToDo.Models.Models;

namespace ToDo.Tests.Data
{
    [TestFixture]
    public class ToDoDbContextTests
    {
        private SqliteConnection _connection = null!;
        private ToDoDbContext _context = null!;

        [SetUp]
        public async Task SetUp()
        {
            _connection = new SqliteConnection("Data Source=:memory:");

            await _connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ToDoDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ToDoDbContext(options);

            await _context.Database.EnsureCreatedAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.DisposeAsync();
            await _connection.DisposeAsync();
        }


        // ==========================================
        // USER TESTS
        // ==========================================

        [Test]
        public async Task CreateUser_ShouldSaveUserSuccessfully()
        {
            // Arrange
            var user = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = "daniel@example.com",
                PasswordHash = "sample_hash"
            };

            // Act
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var savedUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == user.Email);

            // Assert
            Assert.That(savedUser, Is.Not.Null);
            Assert.That(savedUser!.UserId, Is.GreaterThan(0));
            Assert.That(savedUser.Email, Is.EqualTo(user.Email));
        }


        [Test]
        public async Task CreateUser_WithMissingEmail_ShouldThrowException()
        {
            // Arrange
            var user = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = null!,
                PasswordHash = "sample_hash"
            };

            // Act
            _context.Users.Add(user);

            // Assert
            Assert.ThrowsAsync<DbUpdateException>(
                async () => await _context.SaveChangesAsync());
        }


        [Test]
        public async Task CreateUser_WithDuplicateEmail_ShouldThrowException()
        {
            // Arrange
            var firstUser = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = "daniel@example.com",
                PasswordHash = "hash1"
            };

            var secondUser = new User
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "daniel@example.com",
                PasswordHash = "hash2"
            };

            // Act
            _context.Users.Add(firstUser);
            await _context.SaveChangesAsync();

            _context.Users.Add(secondUser);

            // Assert
            Assert.ThrowsAsync<DbUpdateException>(
                async () => await _context.SaveChangesAsync());
        }


        [Test]
        public async Task CreateUser_WithoutBooleanValues_ShouldUseDatabaseDefaults()
        {
            // Arrange
            var firstName = "Daniel";
            var lastName = "Iheanacho";
            var email = "daniel@example.com";
            var passwordHash = "sample_hash";

            // Act
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"""
                 INSERT INTO "Users"
                 ("FirstName", "LastName", "Email", "PasswordHash")
                 VALUES
                 ({firstName}, {lastName}, {email}, {passwordHash})
                 """);

            var savedUser = await _context.Users
                .SingleAsync(u => u.Email == email);

            // Assert
            Assert.That(savedUser.IsActive, Is.True);
            Assert.That(savedUser.IsProgrammer, Is.False);
        }


        // ==========================================
        // TODO ITEM TESTS
        // ==========================================

        [Test]
        public async Task CreateToDoItem_ShouldAssociateWithCorrectUser()
        {
            // Arrange
            var user = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = "daniel@example.com",
                PasswordHash = "sample_hash"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var todoItem = new ToDoItem
            {
                UserId = user.UserId,
                Title = "Learn EF Core"
            };

            // Act
            _context.ToDoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            var savedTask = await _context.ToDoItems
                .FirstOrDefaultAsync(t => t.ToDoItemId == todoItem.ToDoItemId);

            // Assert
            Assert.That(savedTask, Is.Not.Null);
            Assert.That(savedTask!.UserId, Is.EqualTo(user.UserId));
        }


        // ==========================================
        // STEP TESTS
        // ==========================================

        [Test]
        public async Task CreateStep_ShouldAssociateWithCorrectToDoItem()
        {
            // Arrange
            var user = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = "daniel@example.com",
                PasswordHash = "sample_hash"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var todoItem = new ToDoItem
            {
                UserId = user.UserId,
                Title = "Learn EF Core"
            };

            _context.ToDoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            var step = new Step
            {
                ToDoItemId = todoItem.ToDoItemId,
                Title = "Understand DbContext"
            };

            // Act
            _context.Steps.Add(step);
            await _context.SaveChangesAsync();

            var savedStep = await _context.Steps
                .FirstOrDefaultAsync(s => s.StepId == step.StepId);

            // Assert
            Assert.That(savedStep, Is.Not.Null);
            Assert.That(savedStep!.ToDoItemId,
                Is.EqualTo(todoItem.ToDoItemId));
        }


        // ==========================================
        // CASCADE DELETE TEST
        // ==========================================

        [Test]
        public async Task DeleteUser_ShouldDeleteAssociatedToDoItemsAndSteps()
        {
            // Arrange
            var user = new User
            {
                FirstName = "Daniel",
                LastName = "Iheanacho",
                Email = "daniel@example.com",
                PasswordHash = "sample_hash"
            };

            var todoItem1 = new ToDoItem
            {
                Title = "Learn EF Core"
            };

            var todoItem2 = new ToDoItem
            {
                Title = "Learn NUnit"
            };

            var step1 = new Step
            {
                Title = "Understand DbContext"
            };

            var step2 = new Step
            {
                Title = "Understand Relationships"
            };

            var step3 = new Step
            {
                Title = "Write Tests"
            };

            user.ToDoItems.Add(todoItem1);
            user.ToDoItems.Add(todoItem2);

            todoItem1.Steps.Add(step1);
            todoItem1.Steps.Add(step2);
            todoItem2.Steps.Add(step3);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userId = user.UserId;

            // Detach all tracked entities so the database
            // cascade behaviour is tested.
            _context.ChangeTracker.Clear();

            // Act
            var userToDelete = await _context.Users
                .SingleAsync(u => u.UserId == userId);

            _context.Users.Remove(userToDelete);
            await _context.SaveChangesAsync();

            // Assert
            var remainingUsers = await _context.Users.CountAsync();
            var remainingTasks = await _context.ToDoItems.CountAsync();
            var remainingSteps = await _context.Steps.CountAsync();

            Assert.That(remainingUsers, Is.EqualTo(0));
            Assert.That(remainingTasks, Is.EqualTo(0));
            Assert.That(remainingSteps, Is.EqualTo(0));
        }
    }
}