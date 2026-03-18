using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt5_Okfks_Leshukov
{
    
    public class BlockSearch:IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();
        [Fact]
        public void SearchNoteWithAll()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement seacrh = _driver.FindElement(By.Id("searchInput"));
            seacrh.SendKeys("note1");
            Thread.Sleep(500);
            IWebElement note = _driver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]"));
            note.Click();
            Thread.Sleep(500);
            IWebElement noteTitle = _driver.FindElement(By.Id("noteTitle"));
            string excepted = "note1";
            Assert.Equal(excepted,noteTitle.GetAttribute("value"));
        }

        public void Dispose() {
            _driver.Close();
        }
    }
}
