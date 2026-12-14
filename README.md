
# ShopSphere

A full-stack e-commerce web application developed using C# and ASP.NET Core MVC.

ShopSphere is a personal development project built from scratch. It provides an online shopping experience, including product browsing, search, shopping cart functionality, checkout and email verification.

## Screenshots

### Home Page
![Home Page](Screenshots/home-page.PNG)

### Products
![Products](Screenshots/products.PNG)

### Product Details
![Product Details](Screenshots/item-view.PNG)

### Shopping Cart
![Shopping Cart](Screenshots/cart-page.PNG)

### Checkout
![Checkout](Screenshots/payment-page.PNG)

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- Microsoft SQL Server
- HTML5
- CSS3
- JavaScript
- Bootstrap

## Features

- Product browsing and category filtering
- Product search and sorting
- Shopping cart with quantity management
- Product discounts and price calculations
- Checkout system
- Email verification during checkout
- Order placement and management
- Session-based cart functionality
- Responsive user interface

## Responsive Design

ShopSphere is designed to work across different screen sizes, including desktop computers, tablets and mobile devices. The layout and interface adapt to provide a consistent shopping experience regardless of the device being used.

## Requirements

To run this project locally, you will need:

- Visual Studio 2022 or another compatible .NET IDE
- .NET 8 SDK
- Microsoft SQL Server
- SQL Server Management Studio (optional)
- Entity Framework Core tools
- An SMTP server and valid email credentials

## Configuration

Before running the application, some configuration is required.

### 1. Database Configuration

Update the connection string in `appsettings.json` to match your local SQL Server instance.

### 2. SMTP Configuration

ShopSphere uses email functionality for verification and order-related communication.

You will need access to an SMTP server and valid credentials. You can use your own mail server or obtain credentials from a free SMTP email service.

The following settings are required:

- SMTP Server
- SMTP Port
- Sender Email Address
- Sender Password or App Password

Make sure to keep your credentials private and never commit them to a public repository.

### 3. Database Setup

After configuring your database connection, apply the Entity Framework Core migrations to create the database.

```bash
dotnet ef database update
```

If the Entity Framework Core CLI tools are not installed, you can install them using:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Run the Application

Restore the required NuGet packages and start the application:

```bash
dotnet restore
dotnet run
```

## Customization

You are free to experiment with the project, modify its appearance, change the store name, replace the products, adjust the layout or customize the functionality to suit your needs.

The project can be used as a starting point for learning and experimenting with ASP.NET Core MVC and e-commerce development.

## License and Copyright

ShopSphere and its original source code, design and implementation are my own work. All copyright rights remain with the original author.

You may modify the project for personal learning and experimentation, including changing its name and appearance. However, this does not transfer ownership or copyright of the original work.

For permission to redistribute, publish or use the project commercially, please contact the author first.

## Author

Developed independently using C# and ASP.NET Core MVC.
