# Microsoft Toys Regional Retailer Shopping App - Development Plan

## Project Overview
A basic online shopping application serving regional retailers for purchasing Microsoft-themed toys and plushies. The application will be simple, lightweight, and capable of running locally with deployment to Azure for production use.

## Product Scope
- **Product Line**: Microsoft-themed toys and plushies (Xbox controllers, Windows logos, Office mascots, Azure cloud plushies, etc.)
- **Target Users**: Regional retailers purchasing wholesale/bulk orders
- **Concurrent Users**: 100 simultaneous users
- **Basic Features**: Product browsing, cart management, basic checkout process

## Technology Stack
b
### Backend
- **Framework**: ASP.NET Core MVC
- **Runtime**: .NET 8
- **Data Storage**: In-memory collections (no database)
- **Development**: Visual Studio or VS Code

### Frontend
- **HTML**: Semantic HTML5
- **CSS**: Custom CSS (basic styling)
- **JavaScript**: Vanilla JavaScript (no frameworks)
- **Images**: Local static files

### Infrastructure & Hosting
- **Local Development**: IIS Express or Kestrel
- **Production Hosting**: Azure App Service (Basic or Standard tier)
- **Deployment**: Visual Studio Publish or Azure DevOps
- **No Authentication**: Anonymous access only

## Application Architecture

### Project Structure
```
MicrosoftToysShop/
├── Controllers/
│   ├── HomeController.cs
│   ├── ProductsController.cs
│   └── CartController.cs
├── Models/
│   ├── Product.cs
│   ├── CartItem.cs
│   └── Order.cs
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Products/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   ├── Cart/
│   │   └── Index.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ViewImports.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   ├── js/
│   │   └── site.js
│   └── images/
│       └── products/
├── Data/
│   └── ProductData.cs (static product data)
└── Program.cs
```

### Pages Structure
1. **Home Page** (`/`)
   - Featured Microsoft toy collections
   - Navigation to product catalog

2. **Product Catalog** (`/Products`)
   - Grid layout with product images
   - Basic filtering by category
   - Simple search functionality

3. **Product Detail** (`/Products/Details/{id}`)
   - Large product image
   - Detailed descriptions
   - Add to cart button

4. **Shopping Cart** (`/Cart`)
   - Item list with quantities
   - Price calculations
   - Remove/update items
   - Simple checkout summary

### Data Storage (In-Memory)
- **ProductData.cs**: Static list of products
- **Session Storage**: For cart items (using ASP.NET Core Session)
- **No Database**: All data stored in memory/session

### Sample Product Categories
1. **Xbox Collection**
   - Xbox Controller plushies
   - Xbox console miniatures
   - Gaming character toys

2. **Windows Collection**
   - Windows logo stress balls
   - Start button keychains
   - Clippy plushies

3. **Office Collection**
   - Excel spreadsheet notebooks
   - PowerPoint presentation toys
   - Teams meeting plushies

4. **Azure Collection**
   - Cloud storage boxes
   - Virtual machine toys
   - Azure logo merchandise

## Sample Product Data

### Product 1: Xbox Controller Plushie
- **Name**: "Xbox Wireless Controller Plush"
- **Price**: $24.99
- **Description**: "Soft, cuddly replica of the iconic Xbox controller"
- **Category**: Xbox Collection
- **Stock**: 150 units
- **Images**: 
  - `xbox-controller-plush-front.jpg`
  - `xbox-controller-plush-side.jpg`

### Product 2: Windows Start Button Stress Ball
- **Name**: "Windows Start Button Stress Reliever"
- **Price**: $8.99
- **Description**: "Squeeze away stress with the classic Windows start button"
- **Category**: Windows Collection
- **Stock**: 200 units
- **Images**:
  - `windows-start-stress-ball.jpg`

### Product 3: Teams Meeting Plushie
- **Name**: "Microsoft Teams Meeting Mascot"
- **Price**: $19.99
- **Description**: "Adorable representation of virtual meetings"
- **Category**: Office Collection
- **Stock**: 100 units
- **Images**:
  - `teams-meeting-plush.jpg`

## Sample Product Data (Static)

### ProductData.cs Implementation
```csharp
public static class ProductData
{
    public static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product 
            { 
                Id = 1, 
                Name = "Xbox Controller Plushie", 
                Price = 24.99m, 
                Description = "Soft, cuddly replica of the iconic Xbox controller",
                Category = "Xbox Collection",
                ImageUrl = "/images/products/xbox-controller-plush.jpg",
                Stock = 150 
            },
            new Product 
            { 
                Id = 2, 
                Name = "Windows Start Button Stress Ball", 
                Price = 8.99m, 
                Description = "Squeeze away stress with the classic Windows start button",
                Category = "Windows Collection",
                ImageUrl = "/images/products/windows-start-stress-ball.jpg",
                Stock = 200 
            },
            new Product 
            { 
                Id = 3, 
                Name = "Microsoft Teams Meeting Mascot", 
                Price = 19.99m, 
                Description = "Adorable representation of virtual meetings",
                Category = "Office Collection",
                ImageUrl = "/images/products/teams-meeting-plush.jpg",
                Stock = 100 
            },
            new Product 
            { 
                Id = 4, 
                Name = "Azure Cloud Pillow", 
                Price = 32.99m, 
                Description = "Fluffy cloud-shaped pillow representing Azure services",
                Category = "Azure Collection",
                ImageUrl = "/images/products/azure-cloud-pillow.jpg",
                Stock = 75 
            },
            new Product 
            { 
                Id = 5, 
                Name = "Excel Spreadsheet Notebook", 
                Price = 12.99m, 
                Description = "Grid-lined notebook that looks like an Excel spreadsheet",
                Category = "Office Collection",
                ImageUrl = "/images/products/excel-notebook.jpg",
                Stock = 300 
            }
        };
    }
}
```

## Data Models

### Product.cs
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string ImageUrl { get; set; }
    public int Stock { get; set; }
}
```

### CartItem.cs
```csharp
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string ImageUrl { get; set; }
    public decimal Total => Price * Quantity;
}
```

### Cart.cs
```csharp
public class Cart
{
    public List<CartItem> Items { get; set; } = new List<CartItem>();
    public decimal TotalAmount => Items.Sum(item => item.Total);
    public int TotalItems => Items.Sum(item => item.Quantity);
}
```

## Performance & Scalability Considerations

### For 100 Concurrent Users (Basic Setup)
1. **Azure App Service Plan**: Basic B1 or Standard S1
   - 1 core, 1.75 GB RAM (Basic B1)
   - Suitable for simple applications
   - 99.95% SLA

2. **Session Management**
   - In-memory session storage for cart items
   - Session timeout: 30 minutes
   - Lightweight data structure

3. **Static File Serving**
   - Local images served directly from wwwroot
   - Basic caching headers
   - Simple image optimization

4. **Application Optimization**
   - Minimal JavaScript usage
   - Simple CSS without preprocessors
   - In-memory data access (very fast)

## Local Development Setup

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code
- Web browser for testing

### Running Locally
1. Clone/create the project
2. Open in Visual Studio or VS Code
3. Run `dotnet run` or use F5 in Visual Studio
4. Navigate to `https://localhost:5001` or `http://localhost:5000`

### Local Features
- Hot reload during development
- No database setup required
- Instant startup
- All data reset on application restart

## Development Phases

### Phase 1: Basic Setup (Week 1)
- Create ASP.NET Core MVC project
- Set up basic project structure
- Create Product and Cart models
- Implement static ProductData class

### Phase 2: Core Views (Week 2)
- Design Home page with product showcase
- Create Products listing page
- Build Product details page
- Implement basic CSS styling

### Phase 3: Shopping Cart (Week 3)
- Implement cart functionality with sessions
- Add/remove items from cart
- Create cart view with totals
- Basic JavaScript for cart interactions

### Phase 4: Deployment (Week 4)
- Test locally thoroughly
- Set up Azure App Service
- Deploy application to Azure
- Configure custom domain (optional)

## Required Images (Static Files)
Place these in `wwwroot/images/products/`:
1. `xbox-controller-plush.jpg`
2. `windows-start-stress-ball.jpg`
3. `teams-meeting-plush.jpg`
4. `azure-cloud-pillow.jpg`
5. `excel-notebook.jpg`

## Controllers Implementation

### HomeController.cs
```csharp
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var featuredProducts = ProductData.GetProducts().Take(3).ToList();
        return View(featuredProducts);
    }
}
```

### ProductsController.cs
```csharp
public class ProductsController : Controller
{
    public IActionResult Index(string category = "")
    {
        var products = ProductData.GetProducts();
        if (!string.IsNullOrEmpty(category))
        {
            products = products.Where(p => p.Category == category).ToList();
        }
        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = ProductData.GetProducts().FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();
        return View(product);
    }
}
```

### CartController.cs
```csharp
public class CartController : Controller
{
    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    [HttpPost]
    public IActionResult AddToCart(int productId, int quantity = 1)
    {
        var product = ProductData.GetProducts().FirstOrDefault(p => p.Id == productId);
        if (product != null)
        {
            var cart = GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }
            
            SaveCart(cart);
        }
        return RedirectToAction("Index");
    }

    private Cart GetCart()
    {
        var cart = HttpContext.Session.GetObjectFromJson<Cart>("Cart") ?? new Cart();
        return cart;
    }

    private void SaveCart(Cart cart)
    {
        HttpContext.Session.SetObjectAsJson("Cart", cart);
    }
}
```

## Azure Deployment

### Azure App Service Setup
1. **Create Resource Group**: `rg-microsoft-toys-shop`
2. **Create App Service Plan**: Basic B1 ($13.14/month)
3. **Create Web App**: 
   - Runtime: .NET 8
   - Operating System: Windows or Linux
   - Region: Choose closest to your users

### Deployment Options
1. **Visual Studio Publish**
   - Right-click project → Publish
   - Select Azure App Service
   - Sign in and select your app service

2. **Azure DevOps (CI/CD)**
   - Connect GitHub repo to Azure DevOps
   - Set up build and release pipeline
   - Automatic deployment on code changes

3. **GitHub Actions**
   - Use Azure Web App deployment action
   - Deploy on push to main branch

### Configuration in Azure
- **App Settings**: Configure any environment variables
- **Custom Domains**: Add custom domain if needed
- **SSL Certificates**: Free managed certificates available

## Estimated Costs (Monthly)
- **Azure App Service (Basic B1)**: ~$13.14
- **Custom Domain** (optional): ~$12/year
- **Total Estimated**: ~$13-14/month

## Local Development Commands
```bash
# Create new project
dotnet new mvc -n MicrosoftToysShop

# Run locally
dotnet run

# Build for production
dotnet publish -c Release

# Install required packages (if needed)
dotnet add package Microsoft.AspNetCore.Session
```

## Success Metrics
1. **Performance**: Page load time < 3 seconds
2. **Availability**: 99.9% uptime on Azure
3. **Functionality**: All cart operations work correctly
4. **User Experience**: Clean, simple interface
5. **Local Development**: Runs smoothly on developer machines

## Next Steps
1. **Create ASP.NET Core MVC Project**
   - Use `dotnet new mvc` template
   - Set up basic project structure

2. **Implement Models and Data**
   - Create Product, CartItem, and Cart models
   - Implement static ProductData class

3. **Build Controllers and Views**
   - Home, Products, and Cart controllers
   - Corresponding Razor views

4. **Add Static Content**
   - Basic CSS styling
   - Product images
   - Simple JavaScript for cart interactions

5. **Test Locally**
   - Verify all functionality works
   - Test with multiple products and cart operations

6. **Deploy to Azure**
   - Set up Azure App Service
   - Deploy using Visual Studio or command line

This simplified plan focuses on creating a basic, functional shopping application that runs locally and can be easily deployed to Azure without complex dependencies or authentication systems.