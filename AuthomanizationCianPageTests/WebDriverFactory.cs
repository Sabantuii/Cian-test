using System;

namespace AuthomanizationCianPageTests
{
    public static class WebDriverFactory
    {
        // Этот метод создает и возвращает чистый оригинальный ChromeDriver без конфликтов
        public static OpenQA.Selenium.IWebDriver CreateDriver()
        {
            return new OpenQA.Selenium.Chrome.ChromeDriver();
        }
    }
}