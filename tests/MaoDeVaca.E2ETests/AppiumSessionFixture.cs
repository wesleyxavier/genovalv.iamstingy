using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;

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
            ?? "/src/src/MaoDeVaca.App/bin/Release/net11.0-android37/android-arm64/com.genovalv.maodevaca-Signed.apk";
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

        Driver = new AndroidDriver(new Uri(appiumUrl), options, TimeSpan.FromMinutes(3));
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
    }

    public AndroidDriver Driver { get; }

    public void RestartApp()
    {
        Driver.TerminateApp(AppPackage);
        Driver.ActivateApp(AppPackage);
        WaitForAccessibilityId("BrandTitle");
    }

    public AppiumElement WaitForAccessibilityId(string accessibilityId, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultWaitTimeout);
        return wait.Until(d =>
        {
            var elements = d.FindElements(MobileBy.AccessibilityId(accessibilityId));
            var visible = elements.FirstOrDefault(e => e.Displayed);
            return visible as AppiumElement;
        }) ?? throw new NoSuchElementException($"Elemento '{accessibilityId}' não ficou visível.");
    }

    public void WaitUntilAbsent(string accessibilityId, TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultWaitTimeout);
        wait.Until(d => d.FindElements(MobileBy.AccessibilityId(accessibilityId)).All(e => !e.Displayed));
    }

    public bool IsDisplayed(string accessibilityId)
        => Driver.FindElements(MobileBy.AccessibilityId(accessibilityId)).Any(e => e.Displayed);

    public AppiumElement ScrollToAccessibilityId(string accessibilityId)
    {
        var uiAutomatorSelector =
            $"new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView(new UiSelector().description(\"{accessibilityId}\"))";
        return Driver.FindElement(MobileBy.AndroidUIAutomator(uiAutomatorSelector));
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }
}
