using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;
using System.Data;

namespace Selenium_MSTest_SauceDemo.Tests
{
    [TestClass]
    public class LoginTests
    {
        IWebDriver driver;
        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Setup()
        {
            new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        }

        [DataTestMethod]
        [DataSource(
            "Microsoft.VisualStudio.TestTools.DataSource.CSV",
            "|DataDirectory|\\TestData\\LoginData.csv",
            "LoginData#csv",
            DataAccessMethod.Sequential)]
        public void Login_With_CSV_Data()
        {
            string username = TestContext.DataRow["username"].ToString();
            string password = TestContext.DataRow["password"].ToString();
            string isSuccess = TestContext.DataRow["isSuccess"].ToString();

            driver.FindElement(By.Id("user-name")).Clear();
            driver.FindElement(By.Id("password")).Clear();

            driver.FindElement(By.Id("user-name")).SendKeys(username);
            driver.FindElement(By.Id("password")).SendKeys(password);
            driver.FindElement(By.Id("login-button")).Click();

            if (isSuccess == "true")
            {
                Assert.IsTrue(driver.Url.Contains("inventory"),
                    "Expected login success but failed");
            }
            else
            {
                Assert.IsTrue(
                    driver.FindElement(By.CssSelector("[data-test='error']")).Displayed,
                    "Expected login failure but succeeded");
            }
        }

        [TestCleanup]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
