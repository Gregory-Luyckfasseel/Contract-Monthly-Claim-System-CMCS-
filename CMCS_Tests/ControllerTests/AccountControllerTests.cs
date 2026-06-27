using Microsoft.VisualStudio.TestTools.UnitTesting;
using CMCS.Controllers;
using CMCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CMCS.Tests
{
    [TestClass]
    public class AccountControllerTests : TestBase
    {
        [TestMethod]
        public void Login_WithValidLecturerCredentials_RedirectsToLecturerDashboard()
        {
            var context = GetDbContext("LecturerLoginTest");

            // Seed lecturer
            var lecturer = new Lecturer
            {
                LecturerID = 1,
                Email = "lecturer@test.com",
                PasswordHash = "pass123",
                Role = "Lecturer",
                FirstName = "John",
                LastName = "Smith"
            };
            context.Lecturers.Add(lecturer);
            context.SaveChanges();

            var controller = new AccountController(context);
            controller.ControllerContext.HttpContext = new DefaultHttpContext
            {
                Session = new DummySession()
            };

            var model = new LoginViewModel { Email = "lecturer@test.com", PasswordHash = "pass123" };

            var result = controller.Index(model) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Dashboard", result.ActionName);
            Assert.AreEqual("Lecturer", result.ControllerName);
        }

        [TestMethod]
        public void Login_WithInvalidCredentials_ReturnsViewWithErrorMessage()
        {
            var context = GetDbContext("InvalidLoginTest");
            var controller = new AccountController(context);
            controller.ControllerContext.HttpContext = new DefaultHttpContext
            {
                Session = new DummySession()
            };

            var model = new LoginViewModel { Email = "wrong@test.com", PasswordHash = "bad" };

            var result = controller.Index(model) as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Invalid email or password.", controller.ViewBag.ErrorMessage);
        }

        [TestMethod]
        public void Login_WithValidApproverCredentials_RedirectsToApproverDashboard()
        {
            var context = GetDbContext("ApproverLoginTest");

            var approver = new Approver
            {
                ApproverID = 1,
                Email = "approver@test.com",
                PasswordHash = "pass123",
                Role = "Approver",
                FirstName = "Alice",
                LastName = "Brown"
            };
            context.Approvers.Add(approver);
            context.SaveChanges();

            var controller = new AccountController(context);
            controller.ControllerContext.HttpContext = new DefaultHttpContext
            {
                Session = new DummySession()
            };

            var model = new LoginViewModel { Email = "approver@test.com", PasswordHash = "pass123" };
            var result = controller.Index(model) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("ApproverDashboard", result.ActionName);
            Assert.AreEqual("Approver", result.ControllerName);
        }

        [TestMethod]
        public void Login_WithValidCoordinatorCredentials_RedirectsToCoordinatorDashboard()
        {
            var context = GetDbContext("CoordinatorLoginTest");

            var coordinator = new Coordinator
            {
                CoordinatorID = 1,
                Email = "coordinator@test.com",
                PasswordHash = "pass123",
                Role = "Coordinator",
                FirstName = "Bob",
                LastName = "Green"
            };
            context.Coordinators.Add(coordinator);
            context.SaveChanges();

            var controller = new AccountController(context);
            controller.ControllerContext.HttpContext = new DefaultHttpContext
            {
                Session = new DummySession()
            };

            var model = new LoginViewModel { Email = "coordinator@test.com", PasswordHash = "pass123" };
            var result = controller.Index(model) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("CoordinatorDashboard", result.ActionName);
            Assert.AreEqual("Coordinator", result.ControllerName);
        }
    }
}
