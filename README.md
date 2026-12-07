# Gym Hub – Gym Management System

Gym Hub is a web-based gym management system built with **ASP.NET Core MVC**, **C#**, **Entity Framework Core**, and **SQL Server**. The platform connects trainees, coaches, and administrators through dedicated experiences and role-based functionality.

Visitors can discover the platform and read articles before registering. After creating an account, trainees can explore coaches, access their training plans, read articles, share feedback, and manage their personal profiles.

## Home Page

The Home Page is the first page visitors see when they access Gym Hub. It introduces the platform, provides information about who we are, and gives visitors the opportunity to explore published articles before creating an account.

<p align="center">
  <img src="ScreenShoots/HomePage1.png" alt="Gym Hub Home Page" width="80%" />
</p>

<p align="center">
  <img src="ScreenShoots/HomePage2.png" alt="Gym Hub Home Page – Additional View" width="80%" />
</p>

## Trainee Features

### Registration and Account Management

Trainees can create an account using their email address and provide the required personal information during registration. The system sends an email confirmation link to verify the email address.

Once the email is confirmed, trainees can log in using their credentials. If they forget their password, they can request a password reset email and use the link sent to their inbox to set a new password.

<p align="center">
  <img src="ScreenShoots/Registration.png" alt="Trainee Registration" width="48%" />
  <img src="ScreenShoots/Login.png" alt="Login" width="48%" />
</p>

<p align="center">
  <img src="ScreenShoots/ForgetPassword.png" alt="Forgot Password" width="48%" />
  <img src="ScreenShoots/TraineeProfile.png" alt="Trainee Profile" width="48%" />
</p>

### Explore Coaches

Trainees can browse the available coaches, explore their profiles, and learn more about the coaches on the platform.

<p align="center">
  <img src="ScreenShoots/ExploreCoaches.png" alt="Explore Coaches" width="80%" />
</p>

### Coach Subscription Requests and Training Plans

Trainees can send subscription requests to coaches. Once a coach accepts a request and the trainee becomes subscribed, the trainee can access the training plan assigned by that coach and view its exercises.

<p align="center">
  <img src="ScreenShoots/SubscriptionRequest.png" alt="Subscription Request" width="48%" />
  <img src="ScreenShoots/GetMyTrainingPlane.png" alt="Trainee Training Plan" width="48%" />
</p>

### Articles and Feedback

Trainees can explore published articles and share feedback through the platform.

<p align="center">
  <img src="ScreenShoots/ArticleAndFeedBack.png" alt="Articles and Feedback" width="80%" />
</p>

<p align="center">
  <img src="ScreenShoots/AddFeedBack.png" alt="Add Feedback" width="80%" />
</p>

## Coach Features

Coaches have a dedicated dashboard to manage their coaching activities and trainees. They can:

- View their dashboard and coaching information.
- Manage their personal details.
- Review incoming trainee subscription requests and accept or reject them.
- Explore the trainees who are subscribed to them.
- Create training plans for their trainees and add exercises to those plans.
- Publish and manage articles.

<p align="center">
  <img src="ScreenShoots/CoachDashBoard.png" alt="Coach Dashboard" width="80%" />
</p>

<p align="center">
  <img src="ScreenShoots/CoachPersonalDtails.png" alt="Coach Personal Details" width="48%" />
  <img src="ScreenShoots/ExploreActiveTrainee.png" alt="Explore Active Trainees" width="48%" />
</p>

<p align="center">
  <img src="ScreenShoots/CoachCreateTrainingPlaneForTrainee.png" alt="Create a Training Plan and Add Exercises" width="80%" />
</p>

<p align="center">
  <img src="ScreenShoots/CoachCreateArticle.png" alt="Create an Article" width="48%" />
  <img src="ScreenShoots/ManageArticle.png" alt="Manage Articles" width="48%" />
</p>

## Admin Features

Administrators have a dedicated dashboard that provides an overview of the system through statistics, including user, coach, trainee, and active subscription counts.

The admin can manage coach applications and coach accounts, including:

- View system statistics for users, coaches, trainees, and active subscriptions.
- Review coach applications and approve or reject them.
- Activate coaches and deactivate them when needed.
- Reactivate previously deactivated coaches.

<p align="center">
  <img src="ScreenShoots/AdminDashBoard.png" alt="Admin Dashboard and System Statistics" width="80%" />
</p>

<p align="center">
  <img src="ScreenShoots/BecomeCoach.png" alt="Become a Coach" width="48%" />
  <img src="ScreenShoots/CoachApplicationFromTrainee.png" alt="Coach Application" width="48%" />
</p>

<p align="center">
  <img src="ScreenShoots/AdminCanActivateCoach.png" alt="Admin Coach Activation Management" width="80%" />
</p>

## Authentication and Authorization

Gym Hub uses **ASP.NET Core Identity** for account management and authentication. The application includes:

- Email confirmation during trainee registration.
- Login and password reset through email.
- Role-based authorization for **Admin**, **Coach**, and **Trainee**.
- Dedicated areas and access permissions based on the user's role.

## Technologies

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **Validation:** FluentValidation for validating application inputs and requests.
- **Email:** MailKit
- **Frontend:** Razor Views, HTML, CSS, JavaScript, Bootstrap

## Project Structure

The project follows the ASP.NET Core MVC structure and separates application responsibilities into areas such as:

- **Controllers** – Handle incoming requests and coordinate application flows.
- **Models** – Contain application entities and data models.
- **ViewModels** – Provide data required by the views.
- **Views** – Contain the Razor UI.
- **Services** – Encapsulate application operations and business logic.
- **Validation** – Contains validation logic implemented with FluentValidation.
- **Migrations** – Contains Entity Framework Core database migrations.
- **wwwroot** – Contains static assets such as stylesheets, scripts, and images.

---

**Built with ASP.NET Core MVC, C#, Entity Framework Core, and SQL Server.**
