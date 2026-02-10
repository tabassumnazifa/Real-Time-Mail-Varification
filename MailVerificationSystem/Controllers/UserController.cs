using MailVerificationSystem.Data;
using MailVerificationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace MailVerificationSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            // Generate token
            user.VerificationToken = Guid.NewGuid().ToString();

            _context.Users.Add(user);
            _context.SaveChanges();

            SendVerificationEmail(user.Email, user.VerificationToken);

            return Content("Registration successful! Check your email to verify.");
        }

        public IActionResult Verify(string token)
        {
            var user = _context.Users.FirstOrDefault(u => u.VerificationToken == token);

            if (user != null)
            {
                user.IsVerified = true;
                _context.SaveChanges();
                return Content("Email verified successfully!");
            }

            return Content("Invalid verification link.");
        }

        private void SendVerificationEmail(string email, string token)
        {
            var verifyLink = $"https://localhost:7004/User/Verify?token={token}";

            var fromAddress = new MailAddress("tabassumnazifa38@gmail.com", "Mail Verify App");
            var toAddress = new MailAddress(email);

            const string fromPassword = "zbnvsakrtqskpeww";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = "Verify your email",
                Body = $"Click here to verify: {verifyLink}"
            };

            smtp.Send(message);
        }
    }
}
