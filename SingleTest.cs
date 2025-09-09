using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
namespace csharp_selenium_browserstack
{
    class SingleTest
    {
        public static void execute()
        {
            // Update your credentials
            String? BROWSERSTACK_USERNAME = Environment.GetEnvironmentVariable("BROWSERSTACK_USERNAME");
            if (BROWSERSTACK_USERNAME is null)
                BROWSERSTACK_USERNAME = "BROWSERSTACK_USERNAME";

            String? BROWSERSTACK_ACCESS_KEY = Environment.GetEnvironmentVariable("BROWSERSTACK_ACCESS_KEY");
            if (BROWSERSTACK_ACCESS_KEY is null)
                BROWSERSTACK_ACCESS_KEY = "BROWSERSTACK_ACCESS_KEY";
            IWebDriver? driver = null;
            ChromeOptions capabilities = new ChromeOptions();
            capabilities.BrowserVersion = "latest";
            Dictionary<string, object> browserstackOptions = new Dictionary<string, object>();
            browserstackOptions.Add("os", "Windows");
            browserstackOptions.Add("osVersion", "10");
            browserstackOptions.Add("performance", "assert");
            browserstackOptions.Add("browserProfiling", "true");
            browserstackOptions.Add("buildName", "lh_debug");
            browserstackOptions.Add("sessionName", "BStack single test");
            browserstackOptions.Add("source", "csharp:sample-main:v1.0");
            browserstackOptions.Add("autoWait", "0");
            browserstackOptions.Add("userName", BROWSERSTACK_USERNAME);
            browserstackOptions.Add("accessKey", BROWSERSTACK_ACCESS_KEY);
            capabilities.AddAdditionalOption("bstack:options", browserstackOptions);
            try {
                driver = new RemoteWebDriver(new Uri("https://hub.browserstack.com/wd/hub/"), capabilities);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                driver.Manage().Window.Maximize();

                // Navigate to Berkeley Group homepage
                driver.Navigate().GoToUrl("https://www.berkeleygroup.co.uk/");

                // Optional: Wait a bit for the page to load completely
                System.Threading.Thread.Sleep(80000);
                try{

                    ((IJavaScriptExecutor)driver).ExecuteScript("browserstack_executor: {\"action\":\"lighthouseAudit\",\"arguments\":{" +
                        "\"executorOutput\": \"json\"," +
                        "\"url\":\"https://www.berkeleygroup.co.uk/\"," +
                        "\"preset\":\"desktop\"," +
                        "\"lhConfig\":{" +
                            "\"extends\":\"lighthouse:default\"," +
                            "\"settings\":{" +
                                "\"maxWaitForFcp\":45000," +
                                "\"maxWaitForLoad\":65000," +
                                "\"formFactor\":\"desktop\"," +
                                // "\"throttling\": \"desktopDense4G\"," +
                                "\"screenEmulation\":{" +
                                    "\"mobile\":false," +
                                    "\"width\":1350," +
                                    "\"height\":940," +
                                    "\"deviceScaleFactor\":1," +
                                    "\"disabled\":false" +
                                "}," +
                                "\"emulatedUserAgent\":\"Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/136.0.0.0 Safari/537.36\"," +
                                "\"skipAudits\":[" +
                                    "\"uses-http2\"," +
                                    "\"modern-http-insight\"," +
                                    "\"bf-cache\"" +
                                "]" +
                            "}" +
                        "}" +
                    "}}");

                    System.Threading.Thread.Sleep(80000);

                }

                catch (NoSuchElementException) { }

                // Accept cookies if the popup appears (optional enhancement)
                try
                {
                    var acceptCookies = driver.FindElement(By.Id("onetrust-accept-btn-handler"));
                    acceptCookies.Click();
                    // System.Threading.Thread.Sleep(40000);
                }
                catch (NoSuchElementException) { }
                // System.Threading.Thread.Sleep(40000);
                // Navigate to the developments page
                driver.Navigate().GoToUrl("https://www.berkeleygroup.co.uk/developments");
                try{

                    ((IJavaScriptExecutor)driver).ExecuteScript("browserstack_executor: {\"action\":\"lighthouseAudit\",\"arguments\":{" +
                        "\"executorOutput\": \"json\"," +
                        "\"url\":\"https://www.berkeleygroup.co.uk/developments\"," +
                        "\"preset\":\"desktop\"," +
                        "\"lhConfig\":{" +
                            "\"extends\":\"lighthouse:default\"," +
                            "\"settings\":{" +
                                "\"maxWaitForFcp\":45000," +
                                "\"maxWaitForLoad\":65000," +
                                "\"formFactor\":\"desktop\"," +
                                // "\"throttling\": \"desktopDense4G\"," +
                                "\"screenEmulation\":{" +
                                    "\"mobile\":false," +
                                    "\"width\":1350," +
                                    "\"height\":940," +
                                    "\"deviceScaleFactor\":1," +
                                    "\"disabled\":false" +
                                "}," +
                                "\"emulatedUserAgent\":\"Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/136.0.0.0 Safari/537.36\"," +
                                "\"skipAudits\":[" +
                                    "\"uses-http2\"," +
                                    "\"modern-http-insight\"," +
                                    "\"bf-cache\"" +
                                "]" +
                            "}" +
                        "}" +
                    "}}");

                    System.Threading.Thread.Sleep(80000);

                }

                catch (NoSuchElementException) { }
                // Wait to see result before closing (just for demo purposes)
                // System.Threading.Thread.Sleep(80000);
            } catch(Exception ex) {
                Console.WriteLine("Encountered an error: " + ex.ToString());
            } finally {
                try{

                    ((IJavaScriptExecutor)driver).ExecuteScript("browserstack_executor: {\"action\":\"lighthouseAudit\",\"arguments\":{" +
                        "\"executorOutput\": \"json\"," +
                        "\"url\":\"https://www.browserstack.com/\"," +
                        "\"preset\":\"desktop\"," +
                        "\"lhConfig\":{" +
                            "\"extends\":\"lighthouse:default\"," +
                            "\"settings\":{" +
                                "\"maxWaitForFcp\":45000," +
                                "\"maxWaitForLoad\":65000," +
                                "\"formFactor\":\"desktop\"," +
                                // "\"throttling\": \"desktopDense4G\"," +
                                "\"screenEmulation\":{" +
                                    "\"mobile\":false," +
                                    "\"width\":1350," +
                                    "\"height\":940," +
                                    "\"deviceScaleFactor\":1," +
                                    "\"disabled\":false" +
                                "}," +
                                "\"emulatedUserAgent\":\"Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/136.0.0.0 Safari/537.36\"," +
                                "\"skipAudits\":[" +
                                    "\"uses-http2\"," +
                                    "\"modern-http-insight\"," +
                                    "\"bf-cache\"" +
                                "]" +
                            "}" +
                        "}" +
                    "}}");

                    System.Threading.Thread.Sleep(80000);

                }

                catch (NoSuchElementException) { }
                driver?.Quit();
            }
        }
    }
}
