using BotHorizonttesDataEmail.Application.Interfaces;
using BotHorizonttesDataEmail.Domain.Settings;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.IO;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace BotHorizonttesDataEmail.Infrastructure.Selenium
{
    public class BotAutomation : IBotAutomation
    {
        private readonly BotSettings _botSettings;

        public BotAutomation(BotSettings botSettings)
        {
            _botSettings = botSettings;
        }

        public async Task ExecuteAsync()
        {
            string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
            var version = FileVersionInfo.GetVersionInfo(chromePath).FileVersion; // ex: "145.0.7632.160"
            new DriverManager().SetUpDriver(new ChromeConfig(), version);

            var options = new OpenQA.Selenium.Chrome.ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            int seconds = 30;
            string code = string.Empty;
            using var driver = new ChromeDriver(options);
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));

          

            driver.Navigate().GoToUrl(_botSettings.Url);
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id(":r2:"))).SendKeys(_botSettings.User);
            driver.FindElement(By.XPath("/html/body/div/div/div/div/div/div/div/div/div[2]/form/div/div[2]/button")).Click();
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("signup-password"))).SendKeys(_botSettings.Password);
            driver.FindElement(By.XPath("/html/body/div/div/div/div/div/div/div/div/div[2]/form/div/div[2]/button[1]")).Click();

            //abri um novo navegador para acessar o email e pegar o codigo de acesso 
            using var driver2 = new ChromeDriver(options);
            var wait2 = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            try
            {


                driver2.Navigate().GoToUrl(_botSettings.UrlEmail);
                driver2.FindElement(By.XPath("/html/body/div[2]/div/div[3]/div/div/div[2]/div[2]/form/div[2]/input")).SendKeys(_botSettings.EmailUser);
                driver2.FindElement(By.XPath("/html/body/div[2]/div/div[3]/div/div/div[2]/div[2]/form/div[4]/input")).SendKeys(_botSettings.EmailPassword);
                driver2.FindElement(By.Id("login_submit")).Click();
                //     wait2.Until(ExpectedConditions.ElementIsVisible(By.Id("activeClientContainer"))).Click();
                //wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//*[@id=\"rcmrowNTg\"]/td[0]/input")));
                var emails = driver.FindElements(By.XPath("/html/body/div[1]/div[3]/div[4]/table[2]/tbody/tr[1]/td[2]"));

                if (emails.Any())
                {
                    emails.First().Click();
                }
                else
                {
                    Console.WriteLine("Nenhum email encontrado na caixa de entrada");
                }
                var bodyemail = driver.FindElement(By.Id("message-htmlpart1")).Text;

                var match = Regex.Match(bodyemail, @"\b\d{6}\b");

                if (!match.Success)
                    throw new Exception("Código de verificação não encontrado");

                code = match.Value;
                driver2.FindElement(By.Id("rcmbtn114")).Click();
                driver2.Quit();
            }
            catch (Exception er)
            {

                Console.WriteLine($"Falho no porcesso para encontrar o codigo no email, Erro ocorrido {er}");
                driver2.FindElement(By.Id("rcmbtn114")).Click();
                driver2.Quit();
            }

            //adicionar o elemento de campo de codigo usar texto da variavel code  enviado pelo email e clicar em submit

          
            wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("btnToggle")))
                .Click();

            await Task.Delay(2000);

           
            driver.FindElement(By.XPath("//*[@id='root']/aside/div[2]/ul/li[13]/p"))
                  .Click();

            await Task.Delay(2000);

           
            driver.FindElement(By.XPath("//*[@id='mui-18-5']/div/div[2]/div/a/p"))
                  .Click();

            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt("iFramePage"));

            driver.FindElement(By.XPath("//*[@id='linhaRow_24']//*[@id='copiar.gif']"))
                  .Click();

            await Task.Delay(500);

            driver.FindElement(By.XPath("//*[@id='linhaRow_25']//*[@id='copiar.gif']"))
                  .Click();

          
            await Task.Delay(TimeSpan.FromMinutes(2));

            driver.SwitchTo().DefaultContent();

           
            try
            {
                driver.FindElement(By.Id("beamerAnnouncementSnippet")).Click();
            }
            catch { }

            driver.FindElement(By.XPath("//*[@id='root']/header/div[2]/div[7]/button"))
                  .Click();

            await Task.Delay(1000);

            driver.FindElement(By.CssSelector("a[href='/sienge/logoff.jsp']"))
                  .Click();
        }
    
    }
}
