using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CollectWordsTest
{
    [TestClass]
    public sealed class CollectWordTests
    {
		[TestMethod]
		public void TestButtonExists()
		{
			//Arrange
			ChromeOptions options = new ChromeOptions();
			options.AddArguments("--headless=new");
			IWebDriver driver = new ChromeDriver(options);
			driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html");

			//Act
			IWebElement button = driver.FindElement(By.Id("btnSave"));
			var buttonText = button.Text;

			//Assert
			Assert.AreEqual("Save", buttonText);
		}

		[TestMethod]
		public void TestSaveMethod()
		{
			//Arrange
			ChromeOptions options = new ChromeOptions();
			options.AddArguments("--headless=new");
			IWebDriver driver = new ChromeDriver(options);
			driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html");

			//Act
			IWebElement input = driver.FindElement(By.Id("inputField"));
			IWebElement save = driver.FindElement(By.Id("btnSave"));
			IWebElement show = driver.FindElement(By.Id("btnShow"));

			input.Clear();
			input.SendKeys("Start"); save.Click();
			input.SendKeys("Next"); save.Click();
			input.SendKeys("End"); save.Click();
			show.Click();

			IWebElement message = driver.FindElement(By.Id("message"));

			var msgExpected = "Start, Next, End";
			var msgActual = message.Text;

			//Assert
			Assert.AreEqual(msgExpected, msgActual);
		}

		[TestMethod]
		public void TestClearMethod()
		{
			//Arrange
			ChromeOptions options = new ChromeOptions();
			options.AddArguments("--headless=new");
			IWebDriver driver = new ChromeDriver(options);
			driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html");

			//Act
			IWebElement input = driver.FindElement(By.Id("inputField"));
			IWebElement save = driver.FindElement(By.Id("btnSave"));
			IWebElement show = driver.FindElement(By.Id("btnShow"));
			IWebElement clear = driver.FindElement(By.Id("btnClear"));

			input.Clear();
			input.SendKeys("Start"); save.Click();
			input.SendKeys("Next"); save.Click();
			input.SendKeys("End"); save.Click();
			clear.Click();
			show.Click();

			IWebElement message = driver.FindElement(By.Id("message"));

			var msgExpected = "";
			var msgActual = message.Text;

			//Assert
			Assert.AreEqual(msgExpected, msgActual);
		}
	}
}
