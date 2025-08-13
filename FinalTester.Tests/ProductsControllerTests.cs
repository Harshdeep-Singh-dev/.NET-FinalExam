using DotNetDrinksWebUI.API; // ← controller lives here in your project
using DotNetDrinksWebUI.Data;
using DotNetDrinksWebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;

namespace FinalTester.Tests
{
    public class ProductsControllerTests
    {
        //Install-Package Microsoft.EntityFrameworkCore.InMemory
        //Install-Package Microsoft.AspNetCore.Mvc
        //Install-Package Microsoft.AspNetCore.Mvc.ViewFeatures
        private ApplicationDbContext BuildContextWithData()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
                .Options;

            var ctx = new ApplicationDbContext(options);

            ctx.Brands.Add(new Brand { Id = 1, Name = "TestBrand", YearFounded = 2000 });
            ctx.Categories.Add(new Category { Id = 1, Name = "TestCategory" });
            ctx.Products.Add(new Product { Id = 1, Name = "TestProduct", Price = 10, Stock = 5, BrandId = 1, CategoryId = 1 });
            ctx.SaveChanges();
            return ctx;
        }

        [Fact]
        public async Task Delete_Get_ReturnsDeleteView_WhenProductExists()
        {
            var ctx = BuildContextWithData();
            var controller = new ProductsController(ctx);

            var result = await controller.Delete(1);

            var viewResult = Assert.IsType<ViewResult>(result);

            Assert.True(string.IsNullOrEmpty(viewResult.ViewName) || viewResult.ViewName == "Delete");

            var model = Assert.IsType<Product>(viewResult.Model);
            Assert.Equal(1, model.Id);
        }

        [Fact]
        public async Task DeleteConfirmed_Post_RemovesProduct_WhenProductExists()
        {
            var ctx = BuildContextWithData();
            var controller = new ProductsController(ctx);

            var result = await controller.DeleteConfirmed(1);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Null(await ctx.Products.FindAsync(1));
        }
    }
}
