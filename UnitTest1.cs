using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumTests
{
    public class Lab5TestsVariant3
    {
        private IWebDriver driver;
        private const string BaseUrl = "https://the-internet.herokuapp.com";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            // Неявне очікування, щоб елементи встигали провантажитись
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        // 1. Checkboxes
        [Test]
        public void Test01_Checkboxes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");
            var checkbox1 = driver.FindElements(By.CssSelector("input[type='checkbox']"))[0];

            // За замовчуванням 1-й чекбокс порожній. Клікаємо, щоб вибрати.
            if (!checkbox1.Selected)
            {
                checkbox1.Click();
            }
            Assert.IsTrue(checkbox1.Selected, "Чекбокс 1 має бути вибраний після кліку.");
        }

        // 2. Add/Remove Elements
        [Test]
        public void Test02_AddRemoveElements()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");
            var addButton = driver.FindElement(By.XPath("//button[text()='Add Element']"));

            addButton.Click();

            var deleteButton = driver.FindElement(By.ClassName("added-manually"));
            Assert.IsTrue(deleteButton.Displayed, "Кнопка Delete має з'явитися після кліку на Add.");
        }

        // 3. Dropdown
        [Test]
        public void Test03_Dropdown()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");
            var dropdown = new SelectElement(driver.FindElement(By.Id("dropdown")));

            dropdown.SelectByText("Option 1");

            Assert.AreEqual("Option 1", dropdown.SelectedOption.Text, "Має бути вибрана Option 1");
        }

        // 4. Inputs
        [Test]
        public void Test04_Inputs()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/inputs");
            var inputField = driver.FindElement(By.TagName("input"));

            inputField.SendKeys("12345");

            // Отримуємо значення атрибуту value
            string enteredValue = inputField.GetAttribute("value");
            Assert.AreEqual("12345", enteredValue, "Поле має містити введені цифри.");
        }

        // 5. Status Codes
        [Test]
        public void Test05_StatusCodes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");
            driver.FindElement(By.LinkText("200")).Click();

            var textBody = driver.FindElement(By.TagName("body")).Text;
            Assert.IsTrue(textBody.Contains("200 status code"), "Сторінка має повідомляти про 200 статус.");
        }

        // 6. Nested Frames
        [Test]
        public void Test06_NestedFrames()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/nested_frames");

            // Перемикаємось на нижній фрейм
            driver.SwitchTo().Frame("frame-bottom");

            var bodyText = driver.FindElement(By.TagName("body")).Text;
            Assert.AreEqual("BOTTOM", bodyText.Trim(), "Текст у нижньому фреймі має бути BOTTOM");
        }

        // 7. Form Authentication
        [Test]
        public void Test07_FormAuthentication()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/login");

            driver.FindElement(By.Id("username")).SendKeys("tomsmith");
            driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
            driver.FindElement(By.TagName("button")).Click();

            var successMessage = driver.FindElement(By.Id("flash")).Text;
            Assert.IsTrue(successMessage.Contains("You logged into a secure area"), "Має бути повідомлення про успішний вхід.");
        }

        // 8. Dynamic Content
        [Test]
        public void Test08_DynamicContent()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_content");

            // Перевіряємо, що на сторінці є 3 блоки з контентом
            var rows = driver.FindElements(By.ClassName("row"));
            // (Всього row там більше, але контентних зазвичай 3 основних у блоці #content)
            var contentRows = driver.FindElements(By.XPath("//div[@id='content']//div[@class='row']"));

            Assert.GreaterOrEqual(contentRows.Count, 3, "Має бути мінімум 3 динамічні блоки.");
        }

        // 9. Disappearing Elements
        [Test]
        public void Test09_DisappearingElements()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/disappearing_elements");

            // Кнопка Home зазвичай завжди є, перевіримо її наявність
            var homeButton = driver.FindElement(By.LinkText("Home"));
            Assert.IsTrue(homeButton.Displayed, "Кнопка Home має відображатися.");
        }

        // 10. Hover
        [Test]
        public void Test10_Hover()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/hovers");

            var avatars = driver.FindElements(By.ClassName("figure"));
            var actions = new Actions(driver);

            // Наводимо мишку на першу аватарку
            actions.MoveToElement(avatars[0]).Perform();

            // Шукаємо текст, який з'являється (user1)
            var caption = avatars[0].FindElement(By.ClassName("figcaption"));
            Assert.IsTrue(caption.Text.Contains("user1"), "Після наведення має з'явитися текст name: user1");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}