# MyShop - E-Commerce MVC Application

MyShop is a full-featured e-commerce web application built with ASP.NET Core MVC. It provides a complete online shopping experience for customers — browsing products, managing a cart, checking out with real payments, and tracking orders — alongside a full admin panel for managing products, categories, and users.

## Features

### Authentication & Authorization

- User registration and login with ASP.NET Core Identity
- Role-based authorization (Admin and Customer roles)
- Role-based redirection after login
- Welcome email sent automatically on registration
- Account locking/unlocking and role promotion, managed by admins

### Product Management (Admin)

- Create, update, delete, and display products
- Upload product images with validation
- Generate unique image names using GUID to prevent conflicts
- Automatically delete old images when a product is updated
- Roll back (delete) uploaded images if the database operation fails

### Category Management (Admin)

- Create, update, delete, and display categories
- Cache categories using `MemoryCache` for faster page loads

### User Management (Admin)

- List and paginate registered users
- Promote a customer to Admin / demote an Admin to Customer
- Lock and unlock user accounts
- Delete user accounts

### Shopping Cart

- Add products to the cart
- Remove products from the cart
- Increase and decrease product quantity
- Clear the cart
- Live cart item count in the navigation bar
- Cart data stored using Session

### Checkout & Payments

- Secure checkout flow powered by **Stripe Checkout**
- Pending order created before payment, then confirmed once Stripe reports success
- Automatic cart clearing after a successful payment
- Graceful handling of cancelled or failed payment attempts

### Order Management (Customer)

- View a list of all personal orders with status (Pending, Paid, Cancelled, Failed)
- View full order details, including items, quantities, and delivery information
- Cancel a pending order, with a styled confirmation dialog (SweetAlert2) before the action is submitted

### Notifications

- Transactional emails (e.g. welcome email) sent via SMTP using a dedicated email service
- HTML email templates

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Stripe.NET (payment processing)
- LINQ
- Bootstrap
- JavaScript / jQuery
- SweetAlert2 (custom confirmation dialogs)
- DataTables
- Session
- MemoryCache

## Design Patterns

- Repository Pattern
- Unit of Work Pattern
- Specification Pattern

## Architecture

The project follows a layered architecture that separates the application into distinct layers:

- **Presentation Layer** (`myshop.Web`) — MVC controllers, views, and client-side assets
- **Business Logic Layer** (`myShop.BLL`) — services, DTOs, and application logic (orders, payments, cart, email, etc.)
- **Data Access Layer** (`myShop.DAL`) — repositories, unit of work, and EF Core configuration
- **Entities** (`myshop.Entities`) — domain models shared across layers

This separation improves maintainability, scalability, and testability.

## File Management

Product images are stored in: