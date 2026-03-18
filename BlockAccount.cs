using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt5_Okfks_Leshukov
{
    public class BlockAccount:IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        [Fact]
        public void SignInAccount()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement welcome = _driver.FindElement(By.Id("welcomeText"));
            string excepted = "Здравствуйте, bamboc!";
            Thread.Sleep(200);
            Assert.Equal(excepted, welcome.Text);
        }
        [Fact]
        public void SignOutAccount()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement logoutBtn = _driver.FindElement(By.Id("logoutBtn"));
            logoutBtn.Click();
            Thread.Sleep(500);
            string except = "Вы вышли из системы.";
            IWebElement mess = _driver.FindElement(By.Id("message"));

            Assert.Contains(except, mess.Text.Trim());


        }


        public void Dispose()
        {
            _driver.Close();
        }
    }
}
