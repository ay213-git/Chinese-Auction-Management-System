🎟️ Chinese Auction Management System
A comprehensive Full-Stack application designed to manage a Chinese Auction event. The system provides a seamless experience for both administrators (managing the event) and customers (participating in the auction).

🚀 Technologies Used
Backend (.NET Web API)
C# / .NET Core Web API

Entity Framework Core: Implemented using the Code-First approach.

Architecture: Multi-layered architecture for high maintainability and separation of concerns.

Security: * JWT (JSON Web Tokens) for secure authentication.

Role-based Authorization: Restricted access using [Authorize(Roles = "manager")].

Custom Middleware: Handles authentication and security flows.

Dependency Injection (DI): Fully utilized for loose coupling.

API Documentation: Integrated Swagger for endpoint testing and filtering.

Logging & Error Handling: Global error handling and logging mechanisms.

Frontend (Angular)
Angular Framework: Single Page Application (SPA) architecture.

Validation: Robust client-side and server-side data validation.

User Interface: Clean, intuitive, and responsive design.

🛠️ Key Features
👨‍💼 Admin Portal (Manager)
Secure Authentication: Access restricted to predefined managers in the database.

Donor Management: Complete CRUD (Create, Read, Update, Delete) operations for donors, including tracking their specific contributions.

Gift Management: Manage the gift catalog, link gifts to donors, set ticket prices, and categorize items.

Purchase Analytics: Real-time monitoring of ticket sales with advanced sorting (e.g., most popular gifts, highest revenue).

Lottery Engine: * Automated drawing process for each gift.

Generated reports for winners and total event revenue.

Bonus Feature: Automatic email notifications to lottery winners.

👤 Customer Portal
User Registration: Secure signup and login process with data validation.

Gift Gallery: Browse all available gifts with filtering options by category and price.

Smart Shopping Cart: * Gifts remain as "Drafts" in the database until the final purchase is confirmed.

Full flexibility to edit/remove items during the draft phase.

Results Transparency: Once the lottery is finalized, users can view winners for every item, and further purchases are disabled.

📂 Project Structure (Layers)
The backend is built with a clear separation of layers:

API Layer: Controllers and Middleware.

BLL (Business Logic Layer): Services and business rules.

DAL (Data Access Layer): Repository pattern and DB Context.

Entities/Models: Database models and DTOs.

📸 Screenshots

⚙️ How to Run
Backend:

Update the connection string in appsettings.json.

Run Update-Database in the Package Manager Console.

Launch the API (Swagger will open automatically).

Frontend:

Navigate to the client folder.

Run npm install.

Run ng serve to view the application in your browser.

💡 Author
Developed as part of a Full-Stack development course. Focus on high-quality code, security, and user experience.