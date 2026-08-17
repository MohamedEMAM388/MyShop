# MyShop - E-Commerce MVC Application

MyShop is an e-commerce web application built using ASP.NET Core MVC. The application provides product and category management for administrators and a shopping cart experience for customers.

## Features

### Authentication & Authorization

- User registration and login
- Role-based authorization
- Admin and Customer roles
- Role-based redirection

### Product Management

- Create products
- Update products
- Delete products
- Display products
- Upload product images
- Validate uploaded images
- Generate unique image names using GUID
- Delete old images when updating products
- Delete uploaded images if the database operation fails

### Category Management

- Create categories
- Update categories
- Delete categories
- Display categories
- Cache categories using MemoryCache

### Shopping Cart

- Add products to the cart
- Remove products from the cart
- Increase and decrease product quantity
- Clear the cart
- Display cart item count
- Store cart data using Session

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- LINQ
- Bootstrap
- JavaScript
- jQuery
- DataTables
- Session
- MemoryCache

## Design Patterns

- Repository Pattern
- Unit of Work Pattern
- Specification Pattern

## Architecture

The project follows a layered architecture that separates the application into different layers:

- Presentation Layer
- Business Logic Layer
- Data Access Layer
- Entities

This separation improves maintainability, scalability, and testability.

## File Management

Product images are stored in:

`wwwroot/uploads/Products`

The application supports image uploading and automatically generates unique file names to prevent conflicts.

## Database

The application uses SQL Server with Entity Framework Core and follows the Code First approach.