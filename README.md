Overview:

EventEase allows users to browse venues, create events, and manage bookings — all through a clean, responsive web interface. Built with ASP.NET Core MVC and deployed entirely on Microsoft Azure, it demonstrates real-world cloud application development including database management, blob storage, and secure deployments.

Features:

Venue Management — create, edit, and delete venues with image uploads
Event Management — schedule events linked to available venues
Booking System — book venues with automatic double-booking prevention
Image Storage — venue photos stored in Azure Blob Storage
Advanced Search — filter and search bookings by date, venue, and event
Validation & Error Handling — prevents invalid operations (e.g. deleting venues with active bookings)
Cloud Deployment — fully hosted on Microsoft Azure


Tech Stack:

CategoryTechnologyLanguageC#FrameworkASP.NET Core MVCORMEntity Framework CoreDatabaseSQL Server / Azure SQL DatabaseCloud StorageAzure Blob StorageDeploymentMicrosoft Azure App ServiceIDEVisual StudioDB ToolSQL Server Management Studio (SSMS)Version ControlGit & GitHub


Getting Started:

Prerequisites:

.NET 8 SDK
Visual Studio 2022
SQL Server / Azure SQL account
Azure Storage account (for Blob Storage)


Azure Deployment:

The application is configured for deployment to Azure App Service. Ensure Azure SQL and Azure Blob Storage resources are provisioned and connection strings updated in Azure App Configuration.

Key Concepts Demonstrated:

Full-stack MVC web development with C# and ASP.NET Core
Cloud deployment and Azure service integration
Database design, migrations, and ORM with Entity Framework Core
Azure Blob Storage for file/image management
Business rule enforcement and exception handling
Advanced SQL views and reporting queries


Author:

Jessica Alvaro
Bachelor of Computer Science & Application Development — IIE Emeris Sandton
jessica.m.alvaro03@gmail.com