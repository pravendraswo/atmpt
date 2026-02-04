using MicrosoftToysShop.Models;

namespace MicrosoftToysShop.Data
{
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
                    Description = "Soft, cuddly replica of the iconic Xbox controller with authentic button details and comfortable grip design.",
                    Category = "Xbox Collection",
                    ImageUrl = "/images/products/xbox-controller-plush.svg",
                    Stock = 150 
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "Windows Start Button Stress Ball", 
                    Price = 8.99m, 
                    Description = "Squeeze away stress with the classic Windows start button design. Perfect for office desks.",
                    Category = "Windows Collection",
                    ImageUrl = "/images/products/windows-start-stress-ball.svg",
                    Stock = 200 
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Microsoft Teams Meeting Mascot", 
                    Price = 19.99m, 
                    Description = "Adorable representation of virtual meetings. Comes with tiny headset and mute button.",
                    Category = "Office Collection",
                    ImageUrl = "/images/products/teams-meeting-plush.svg",
                    Stock = 100 
                },
                new Product 
                { 
                    Id = 4, 
                    Name = "Azure Cloud Pillow", 
                    Price = 32.99m, 
                    Description = "Fluffy cloud-shaped pillow representing Azure cloud services. Super soft and comfortable.",
                    Category = "Azure Collection",
                    ImageUrl = "/images/products/azure-cloud-pillow.svg",
                    Stock = 75 
                },
                new Product 
                { 
                    Id = 5, 
                    Name = "Excel Spreadsheet Notebook", 
                    Price = 12.99m, 
                    Description = "Grid-lined notebook that looks exactly like an Excel spreadsheet. Perfect for planning and calculations.",
                    Category = "Office Collection",
                    ImageUrl = "/images/products/excel-notebook.svg",
                    Stock = 300 
                },
                new Product 
                { 
                    Id = 6, 
                    Name = "PowerPoint Presentation Clicker", 
                    Price = 15.99m, 
                    Description = "Miniature presentation clicker that actually works. Perfect for practice presentations.",
                    Category = "Office Collection",
                    ImageUrl = "/images/products/powerpoint-clicker.svg",
                    Stock = 80 
                },
                new Product 
                { 
                    Id = 7, 
                    Name = "Visual Studio Code Mug", 
                    Price = 18.99m, 
                    Description = "Code in style with this VS Code themed mug. Features syntax highlighting design.",
                    Category = "Developer Collection",
                    ImageUrl = "/images/products/vscode-mug.svg",
                    Stock = 120 
                },
                new Product 
                { 
                    Id = 8, 
                    Name = "GitHub Octocat Plushie", 
                    Price = 22.99m, 
                    Description = "The famous GitHub mascot in plush form. Perfect for any developer's desk.",
                    Category = "Developer Collection",
                    ImageUrl = "/images/products/github-octocat-plush.svg",
                    Stock = 90 
                }
            };
        }

        public static List<string> GetCategories()
        {
            return new List<string>
            {
                "Xbox Collection",
                "Windows Collection", 
                "Office Collection",
                "Azure Collection",
                "Developer Collection"
            };
        }
    }
}