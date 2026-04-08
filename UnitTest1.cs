using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace _1_test;

public class Tests
{
    public IWebDriver driver;
    public WebDriverWait wait;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }

    private void Login()
    {
        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/");

        var login = driver.FindElement(By.Id("Username"));
        login.SendKeys("levenskih007@mail.ru");

        var password = driver.FindElement(By.Id("Password"));
        password.SendKeys("qpalzM51429!");

        var enter = driver.FindElement(By.Name("button"));
        enter.Click();
        wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='Title']")));
    }

    [Test]
    public void AuthorizationTest() // Тест для Desktop
    {
        Login();
        Assert.That(driver.Title, Does.Contain("Новости"), "Не получилось авторизоваться");
    }



    [Test]
    public void ThankYouPostingTest() // Тест для Desktop
    {
        var random = new Random();
        var numran = random.Next(1, 1000);

        Login();

        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/profile/09026074-b53b-4f06-897b-b12158d435a4");
        var button = driver.FindElement(By.XPath("//button[contains(., 'Поблагодарить')]"));
        button.Click();

        var modal = driver.FindElement(By.CssSelector("[data-tid='modal-container']"));
        var gratitude = modal.FindElement(By.CssSelector("[placeholder='Укажите, за что вы благодарите сотрудника']"));
        var sendGratitude = modal.FindElement(By.XPath(".//button[contains(., 'Поблагодарить')]"));
        var text = $"Krutoy chuvak {numran}";
        gratitude.SendKeys(text);
        sendGratitude.Click();

        var gratitudes = driver.FindElement(By.CssSelector(".sc-juXuNZ.sc-bFSbwS.kLoedI.bAKETB"));
        gratitudes.Click();

        var gratitudeInList = wait.Until(d =>
            d.FindElement(By.XPath($"//*[contains(text(), '{text}')]")));

        Assert.That(gratitudeInList.Text, Does.Contain(text), "Благодарность не была опубликована");
    }

    [Test]
    public void OutAccauntTest() // Тест для Desktop
    {
        Login();
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        var avatar = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-tid='Avatar']")));
        avatar.Click();

        var logout = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//*[normalize-space()='Выйти']")));
        logout.Click();

        Assert.That(driver.Title, Does.Contain("Сервис авторизации"), "Не получилсоь выйти из аккаунта");
    }

    [Test]
    public void JoinСommunity() //Тест для Desktop
    {
        Login();
        driver.Navigate()
            .GoToUrl("https://staff-testing.testkontur.ru/communities/2fb3d6aa-0d8f-4d71-85e8-59d2188657cb");
        var createButton = driver.FindElement(By.CssSelector("[data-tid=\"Join\"]"));
        createButton.Click();
        var disappeared = wait.Until(d => d.FindElements(By.CssSelector("[data-tid=\"Join\"]")).Count == 0);
        Assert.That(disappeared, Is.True, "Не удалось вступить в сообщество");
    }

    [Test]
    public void CreateEvent()
    {
        Login();
        driver.Navigate().GoToUrl("https://staff-testing.testkontur.ru/events");
        Thread.Sleep(2000);
        var createbutton = driver.FindElement(By.CssSelector("button[type='button'][tabindex='0']"));
        createbutton.Click();
        Thread.Sleep(5000);
        var name = driver.FindElement(By.XPath("//textarea[@maxlength='100' and @rows='1']"));
        name.SendKeys("testi23940");
        var inn = driver.FindElement(By.CssSelector("input[placeholder='Введите ИНН'][type='text']"));
        inn.SendKeys("766574383322");
        var date1 = driver.FindElement(By.CssSelector("span[inputmode='numeric'][tabindex='0']"));
        date1.SendKeys("14.04.2028");
        var date2 = driver.FindElement(By.XPath("//span[@inputmode='numeric' and @tabindex='0']"));
        date2.SendKeys("29.07.2029");
        var button = driver.FindElement(By.XPath("//button[@type='button' and @tabindex='0']"));
        button.Click();
        var title = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'Управление мероприятием')]")));
        Assert.That(title.Text, Does.Contain("Управление мероприятием"), "Мероприятие не создалось");
    }
}
