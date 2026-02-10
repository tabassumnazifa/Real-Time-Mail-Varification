# Mail Verification System

A simple ASP.NET Core MVC project that demonstrates **user registration with real-time email verification** using Gmail SMTP.  
Perfect as a foundation for secure user authentication systems.

---

## Features

- User registration with Name, Email, and Password
- Sends **real-time verification email** after registration
- Users cannot be considered verified until they click the verification link
- Professional, clean UI with Bootstrap styling
- Easy to extend for login, admin, or student-teacher systems

---

## Technologies Used

- **Backend:** ASP.NET Core 8 MVC
- **Database:** SQL Server / LocalDB (for development)
- **Email:** Gmail SMTP with App Password
- **Frontend:** Bootstrap 5

---

## Project Structure

- **Controllers**
  - `UserController.cs` — handles registration, verification, and email sending
- **Models**
  - `User.cs` — defines user properties including `IsVerified` and `VerificationToken`
- **Data**
  - `AppDbContext.cs` — Entity Framework Core DbContext for database
- **Views**
  - `User/Register.cshtml` — registration form
  - `Home/Index.cshtml` — home page with link to register

---
