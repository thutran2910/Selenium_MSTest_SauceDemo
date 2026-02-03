using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace Selenium_MSTest_SauceDemo.Tests
{
    [TestClass]
    public class CheckoutTests
    {
        IWebDriver driver;

        [TestInitialize]
        public void Setup()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        }

        [TestMethod]
        public void Checkout_Success()
        {
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            driver.FindElement(By.Id("login-button")).Click();

            driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();

            driver.FindElement(By.ClassName("shopping_cart_link")).Click();

            driver.FindElement(By.Id("checkout")).Click();

            driver.FindElement(By.Id("first-name")).SendKeys("Thu");
            driver.FindElement(By.Id("last-name")).SendKeys("Tran");
            driver.FindElement(By.Id("postal-code")).SendKeys("700000");

            driver.FindElement(By.Id("continue")).Click();

            driver.FindElement(By.Id("finish")).Click();

            Assert.IsTrue(
                driver.PageSource.Contains("Thank you for your order"),
                "Checkout failed"
            );
        }

        [TestCleanup]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
