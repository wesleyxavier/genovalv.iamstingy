using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;

// Um único emulador atende todas as classes: os testes rodam em série.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace MaoDeVaca.E2ETests;

/// <summary>
/// Configura e gerencia a sessão Appium UiAutomator2 contra o emulador Android.
/// </summary>
public sealed class AppiumSessionFixture : IDisposable
{
    private const string AppPackage = "com.genovalv.maodevaca";
    private static readonly TimeSpan DefaultWaitTimeout = TimeSpan.FromSeconds(45);

    public AppiumSessionFixture()
    {
        var appiumUrl = Environment.GetEnvironmentVariable("APPIUM_URL")
            ?? "http://android-emulator:4723";
        var apkPath = Environment.GetEnvironmentVariable("APK_PATH")
            ?? "/tmp/maodevaca.apk"; // caminho dentro do container do emulador
        var deviceName = Environment.GetEnvironmentVariable("ANDROID_DEVICE_NAME")
            ?? "Android Emulator";

        var options = new AppiumOptions
        {
            PlatformName = "Android",
            AutomationName = "UiAutomator2",
            DeviceName = deviceName,
            App = apkPath
        };

        options.AddAdditionalAppiumOption("appium:appPackage", AppPackage);
        options.AddAdditionalAppiumOption("appium:appWaitActivity", "*");
        options.AddAdditionalAppiumOption("appium:autoGrantPermissions", true);
        options.AddAdditionalAppiumOption("appium:newCommandTimeout", 180);
        options.AddAdditionalAppiumOption("appium:adbExecTimeout", 120000);
        options.AddAdditionalAppiumOption("appium:uiautomator2ServerInstallTimeout", 120000);
        options.AddAdditionalAppiumOption("appium:uiautomator2ServerLaunchTimeout", 120000);
        options.AddAdditionalAppiumOption("appium:settings[waitForIdleTimeout]", 100);

        Driver = new AndroidDriver(new Uri(appiumUrl), options, TimeSpan.FromMinutes(3));
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
    }

    public AndroidDriver Driver { get; }

    public void ResetApp()
    {
        Driver.TerminateApp(AppPackage);
        Driver.ExecuteScript("mobile: clearApp", new Dictionary<string, object> { ["appId"] = AppPackage });
        Driver.ActivateApp(AppPackage);
        WaitForAccessibilityId("BrandTitle");
    }

    public void RestartApp()
    {
        Driver.TerminateApp(AppPackage);
        Driver.ActivateApp(AppPackage);
        WaitForAccessibilityId("BrandTitle");
    }

    /// <summary>
    /// Espera o elemento ficar visível e rola a lista de cartões quando ele está fora da tela.
    /// O MAUI publica o <c>AutomationId</c> como <c>resource-id</c>.
    /// </summary>
    public AppiumElement WaitForAccessibilityId(string accessibilityId, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultWaitTimeout);
        return wait.Until(d => FindVisible(accessibilityId) ?? TryScroll(accessibilityId))
            ?? throw new NoSuchElementException($"Elemento '{accessibilityId}' não ficou visível.");
    }

    public void WaitUntilAbsent(string accessibilityId, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultWaitTimeout);
        wait.Until(_ => !IsDisplayed(accessibilityId));
    }

    /// <summary>Verifica somente a área visível da tela, sem rolar.</summary>
    public bool IsDisplayed(string accessibilityId)
        => FindVisible(accessibilityId) is not null;

    public AppiumElement ScrollToAccessibilityId(string accessibilityId)
    {
        var uiAutomatorSelector =
            "new UiScrollable(new UiSelector().scrollable(true)).setMaxSearchSwipes(60)" +
            $".scrollIntoView(new UiSelector().resourceId(\"{ResourceId(accessibilityId)}\"))";
        Driver.FindElement(MobileBy.AndroidUIAutomator(uiAutomatorSelector));
        return Driver.FindElement(MobileBy.Id(ResourceId(accessibilityId)));
    }

    private static string ResourceId(string accessibilityId) => $"{AppPackage}:id/{accessibilityId}";

    private AppiumElement? FindVisible(string accessibilityId)
        => Driver.FindElements(MobileBy.Id(ResourceId(accessibilityId))).FirstOrDefault(e => e.Displayed) as AppiumElement;

    private AppiumElement? TryScroll(string accessibilityId)
    {
        try
        {
            return ScrollToAccessibilityId(accessibilityId);
        }
        catch (WebDriverException)
        {
            return null;
        }
    }

    public void TapKey(string keyId) => WaitForAccessibilityId(keyId).Click();

    public void TypeWithKeypad(string text)
    {
        foreach (var ch in text)
        {
            var id = ch switch
            {
                >= '0' and <= '9' => $"Key{ch}",
                ',' or '.' => "KeyComma",
                _ => throw new ArgumentException($"Caractere não suportado: {ch}")
            };
            WaitForAccessibilityId(id).Click();
        }
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }
}
