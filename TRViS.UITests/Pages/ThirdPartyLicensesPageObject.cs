using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Support.UI;
using TRViS.UITests.Infrastructure;

namespace TRViS.UITests.Pages;

public class ThirdPartyLicensesPageObject : PageObject
{
	public ThirdPartyLicensesPageObject(AppiumDriver driver) : base(driver) { }

	public AppiumElement LicenseList => WaitForElement(AutomationIds.ThirdParty.LicenseList);

	// Visible only when hosted as a modal (StartHomePage footer link). The
	// flyout entry was removed once Home gained the footer link, so this is
	// now the only way TPL is reached.
	// Use a generous timeout: on Android the ModalCloseHeader's IsVisible
	// toggle (set in code-behind) may not propagate to the accessibility tree
	// until after the CollectionView's first layout pass completes.
	public AppiumElement ModalCloseButton => WaitForElement(AutomationIds.ThirdParty.ModalCloseButton, TimeSpan.FromSeconds(60));

	public bool IsDisplayed()
		=> PollDisplayed(AutomationIds.ThirdParty.LicenseList, timeoutSeconds: 30);

	/// <summary>
	/// Taps the modal close (X) icon and waits until the license list is gone,
	/// returning to StartHomePage.
	/// </summary>
	public StartHomePageObject CloseModal()
	{
		// Poll for ModalCloseButton to appear in the accessibility tree before
		// clicking. On Android the ModalCloseHeader.IsVisible toggle (set in
		// code-behind) may not propagate to the accessibility tree immediately
		// after the modal opens, so FindByAutomationId can throw NoSuchElement
		// if called too soon.
		var locator = AutomationIdLocator(AutomationIds.ThirdParty.ModalCloseButton);
		var deadline = DateTime.UtcNow.AddSeconds(30);
		Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
		AppiumElement? closeButton = null;
		try
		{
			while (DateTime.UtcNow < deadline)
			{
				var elements = Driver.FindElements(locator);
				if (elements.Count > 0)
				{
					closeButton = (AppiumElement)elements[0];
					break;
				}
				Thread.Sleep(200);
			}
		}
		finally
		{
			Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
		}
		if (closeButton is null)
			throw new OpenQA.Selenium.WebDriverTimeoutException(
				"ModalCloseButton did not appear in the accessibility tree within 30 s.");
		closeButton.Click();
		new WebDriverWait(Driver, TimeSpan.FromSeconds(10))
			.Until(d => d.FindElements(AutomationIdLocator(AutomationIds.ThirdParty.LicenseList)).Count == 0);
		return new StartHomePageObject(Driver);
	}
}
