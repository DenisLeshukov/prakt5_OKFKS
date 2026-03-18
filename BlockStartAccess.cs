using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace prakt5_Okfks_Leshukov
{
    public class BlockStartAccess: IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();
        [Fact]
        public void ButtonSignIn()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement btn = _driver.FindElement(By.Id("authSubmit"));
            string excepted = "Войти";
            Assert.Equal(excepted,btn.Text);
        }
        [Fact]
        public void ButtonSignInOnForm()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement btn = _driver.FindElement(By.Id("loginTab"));
            string excepted = "Вход";
            Assert.Equal(excepted,btn.Text);
        }
        [Fact]
        public void ButtonRegisterAfterClickRegosterOnForm()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement clickbtn = _driver.FindElement(By.Id("registerTab"));
            clickbtn.Click();
            IWebElement btn = _driver.FindElement(By.Id("authSubmit"));
            string excepted = "Зарегистрироваться";
            Assert.Equal(excepted,btn.Text);
        }
        [Fact]
        public void InputLoginTestWithLettersAndNumber()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement input = _driver.FindElement(By.Id("authUsername"));
            input.SendKeys("yyy533");
            string excepted = "yyy533";
            Assert.Equal(excepted,input.GetAttribute("value"));
        }
        [Fact]
        public void InputPasswordTestWithLettersAndNumber()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement input = _driver.FindElement(By.Id("authPassword"));
            input.SendKeys("yyy533");
            string excepted = "yyy533";
            Assert.Equal(excepted,input.GetAttribute("value"));
        }
        [Fact]
        public void RegistrationInputLoginTestWithLettersAndNumber()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement goregister = _driver.FindElement(By.Id("registerTab"));
            goregister.Click();
            IWebElement input = _driver.FindElement(By.Id("authUsername"));
            input.SendKeys("yyy533");
            string excepted = "yyy533";
            Assert.Equal(excepted,input.GetAttribute("value"));
        }
        [Fact]
        public void RegistrationInputPasswordTestWithLettersAndNumber()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement goregister = _driver.FindElement(By.Id("registerTab"));
            goregister.Click();
            
            IWebElement input = _driver.FindElement(By.Id("authPassword"));
            input.SendKeys("yyy533");
            string excepted = "yyy533";
            Assert.Equal(excepted,input.GetAttribute("value"));
        }
        [Fact]
        public void RegistrationInputPasswordTestWithLettersAndNumberException()
        {
            _driver.Url = "https://test.webmx.ru/";

            IWebElement goregister = _driver.FindElement(By.Id("registerTab"));
            goregister.Click();
            IWebElement input = _driver.FindElement(By.Id("authUsername"));
            input.SendKeys("y");
            IAlert alert = _driver.SwitchTo().Alert();
            string excepted = alert.Text;
            Assert.Equal(excepted,alert.Text);
            
           
        }
        [Fact]
        public void IncorrectInputSignIn()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement inputLogin = _driver.FindElement(By.Id("authUsername"));

            inputLogin.SendKeys("bamb");

            IWebElement inputPassword = _driver.FindElement(By.Id("authPassword"));
            inputPassword.SendKeys("bammmmmm");
            IWebElement loginBtn = _driver.FindElement(By.Id("authSubmit"));
            loginBtn.Click();
            Thread.Sleep(200);

            IWebElement message = _driver.FindElement(By.Id("message"));
            const string expectedText = "Неверный логин или пароль.\r\n";

            Assert.Contains(expectedText, message.Text);
        }
        
        public void Dispose()
        {
            _driver.Close();
        }
    }
}