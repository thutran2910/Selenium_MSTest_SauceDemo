using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace Selenium_MSTest_SauceDemo
{
    [TestClass]
    public class AddToCartTests
    {
        IWebDriver driver;

        [TestInitialize]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            driver.FindElement(By.Id("login-button")).Click();
        }

        [TestMethod]
        public void Add_Product_To_Cart_Successfully()
        {
            driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();

            Thread.Sleep(1000);

            string cartCount = driver.FindElement(By.ClassName("shopping_cart_badge")).Text;
            Assert.AreEqual("1", cartCount);

            driver.FindElement(By.ClassName("shopping_cart_link")).Click();

            bool isProductDisplayed =
                driver.FindElement(By.ClassName("inventory_item_name"))
                      .Text
                      .Contains("Sauce Labs Backpack");

            Assert.IsTrue(isProductDisplayed);
        }

        [TestCleanup]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}

