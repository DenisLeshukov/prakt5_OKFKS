using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt5_Okfks_Leshukov
{
    public class BlockMainsAccess:IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();
        [Fact]
        private void WelcomeTextCorrect()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement Login = _driver.FindElement(By.Id("authUsername"));
            IWebElement Password = _driver.FindElement(By.Id("authPassword"));

            Login.SendKeys("bamboc");
            Password.SendKeys("bamboc");
            IWebElement Btn = _driver.FindElement(By.Id("authSubmit"));
            Btn.Click();
            IWebElement welcome = _driver.FindElement(By.Id("welcomeText"));
            string excepted = "Здравствуйте, bamboc!";
            Thread.Sleep(200);
            Assert.Equal(excepted,welcome.Text);
        }
        [Fact]
        private void NewNoteInput()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement Login = _driver.FindElement(By.Id("authUsername"));
            IWebElement Password = _driver.FindElement(By.Id("authPassword"));

            Login.SendKeys("bamboc");
            Password.SendKeys("bamboc");
            IWebElement Btn = _driver.FindElement(By.Id("authSubmit"));
            Btn.Click();
            Thread.Sleep(500);
            
            IWebElement noteTitle = _driver.FindElement(By.Id("noteTitle"));
            noteTitle.SendKeys("noteee");

            string exceptedTitle = "noteee";
            IWebElement noteContent = _driver.FindElement(By.Id("noteContent"));
            noteContent.SendKeys("noteeeDesc");
            string exceptedDesc = "noteeeDesc";
            
            Assert.Multiple(() =>
            {
                Assert.Equal(exceptedTitle, noteTitle.GetAttribute("value"));
                Assert.Equal(exceptedDesc, noteContent.GetAttribute("value"));

            });

        }
        [Fact]
        private void SaveNewNote()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement Login = _driver.FindElement(By.Id("authUsername"));
            IWebElement Password = _driver.FindElement(By.Id("authPassword"));

            Login.SendKeys("bamboc");
            Password.SendKeys("bamboc");
            IWebElement Btn = _driver.FindElement(By.Id("authSubmit"));
            Btn.Click();
            Thread.Sleep(500);
            
            IWebElement noteTitle = _driver.FindElement(By.Id("noteTitle"));
            noteTitle.SendKeys("noteee");

            string exceptedTitle = "noteee";
            IWebElement noteContent = _driver.FindElement(By.Id("noteContent"));
            noteContent.SendKeys("noteeeDesc");
            string exceptedDesc = "noteeeDesc";
            IWebElement saveBtn = _driver.FindElement(By.Id("saveBtn"));
            saveBtn.Click();
            
            Thread.Sleep(500);
            string added = "Заметка создана.";
            IWebElement mess = _driver.FindElement(By.Id("message"));

            Assert.Contains(added, mess.Text.Trim());


        }
        [Fact]
        private void EditNote()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement Login = _driver.FindElement(By.Id("authUsername"));
            IWebElement Password = _driver.FindElement(By.Id("authPassword"));

            Login.SendKeys("bamboc");
            Password.SendKeys("bamboc");
            IWebElement Btn = _driver.FindElement(By.Id("authSubmit"));
            Btn.Click();
            Thread.Sleep(500);

            IWebElement editnote = _driver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]"));
            editnote.Click();



            Thread.Sleep(500);
            
          

            IWebElement title = _driver.FindElement(By.Id("editorTitle"));

            string exceptTitle = "Редактирование заметки";
            Assert.Contains(exceptTitle, title.Text);


        }
        [Fact]
        private void SaveEditNote()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement Login = _driver.FindElement(By.Id("authUsername"));
            IWebElement Password = _driver.FindElement(By.Id("authPassword"));

            Login.SendKeys("bamboc");
            Password.SendKeys("bamboc");
            IWebElement Btn = _driver.FindElement(By.Id("authSubmit"));
            Btn.Click();
            Thread.Sleep(500);

            IWebElement editnote = _driver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]"));
            editnote.Click();
            Thread.Sleep(500);
            
          

            
            IWebElement noteTitle = _driver.FindElement(By.Id("noteTitle"));
            noteTitle.Clear();
            noteTitle.SendKeys("note1");
            IWebElement saveBtn = _driver.FindElement(By.Id("saveBtn"));
            saveBtn.Click();
            string except = "Заметка обновлена.\r\n";
            Thread.Sleep(500);
            IWebElement mess = _driver.FindElement(By.Id("message"));

            Assert.Contains(except, mess.Text.Trim());


        }
        [Fact]
        public void EnableDeleteButton()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement note = _driver.FindElement(By.XPath("//*[@id=\"notesList\"]/li[1]"));
            note.Click();

            Thread.Sleep(500);

            IWebElement deleteBtn = _driver.FindElement(By.Id("deleteBtn"));
            Assert.True(deleteBtn.Enabled);
        }
        [Fact]
        public void CorrectFiltersSearch()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement filters = _driver.FindElement(By.Id("noteScopeFilter"));
            Assert.Multiple(() =>
            {
                Assert.True(filters.Displayed);
                Assert.True(filters.Enabled);
            });
        }

        [Fact]
        public void CorrectSearchInput()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));
            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));

            inputLogin.SendKeys("bamboc");
            inputPassword.SendKeys("bamboc");

            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement searchInput = _driver.FindElement(By.Id("searchInput"));

            Assert.Multiple(() => {
                Assert.True(searchInput.Displayed);
                Assert.True(searchInput.Enabled);
            });
        }


        public void Dispose()
        {
            _driver.Close();
        }
    }
}
