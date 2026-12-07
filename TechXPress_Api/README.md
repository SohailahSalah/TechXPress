# TechXPress API

`TechXPress_Api` is a RESTful Web API built with **.NET 10** and **ASP.NET Core**, using **Entity Framework Core**, **ASP.NET Core Identity**, and **JWT Bearer Authentication**, structured with Repositories, Services, DTOs, Mappers, and Controllers.

## Core Modules
* **Account:** User registration (`Register`), login (`Login`) with JWT token generation, and retrieving user information.
* **Categories:** Creating and listing product categories.
* **Products:** Creating, retrieving, and managing products linked to categories.
* **Cart:** Adding items to the shopping cart and calculating totals.
* **Orders:** Checking out orders from the cart and viewing user orders.
* **Payments:** Recording payments linked to orders.
* **Reviews:** Submitting and viewing product ratings and comments.

## Database & Configuration
* Configured SQL Server (`TechXPressDb`) and JWT settings in `appsettings.json`.
* Scaffolded the `InitialIdentityAndSchema` migration and applied it to the database using `Update-Database`.

## Running & Testing
1. Run the API project from Visual Studio.
2. Open **Swagger UI** to test the endpoints.
3. Register or log in to get a JWT token, paste it into **Authorize**, and test protected endpoints.
## Google OAuth & Local Setup

- **MVC URL & Redirect URI:** Make sure the MVC app runs on `https://localhost:7075` and `/signin-google` is registered as an Authorized redirect URI in Google Cloud Console.
- **Test Users:** If the Google OAuth app is in **Testing** mode, add any test Google account email under **Audience > Test users**.
- **Database Connection:** Update `ConnectionStrings:DefaultConnection` in `TechXPress_Api/appsettings.json` to match your local SQL Server instance (e.g., `.\SQLEXPRESS`).
-