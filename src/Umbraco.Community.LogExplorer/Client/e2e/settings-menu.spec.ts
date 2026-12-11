// The package replaces the core Log Viewer in Settings > Advanced (ADR 0007): with HideCoreLogViewer on, the
// sample sites' default, the menu lists Log Explorer and not the core item. The alias the package excludes
// (`Umb.MenuItem.LogViewer`) has to exist on every major for this to hold, so a rename fails here.
import { expect, test } from "./support/test.js";

test("Settings lists Log Explorer instead of the core Log Viewer", async ({ page }) => {
  // The package reads GET /settings once the backoffice has loaded, then excludes the core item.
  const settingsLoaded = page.waitForResponse((response) => response.url().includes("/log-explorer/api/v1/settings"));
  await page.goto("/umbraco/section/settings");
  expect((await settingsLoaded).ok()).toBe(true);

  const menu = page.locator("umb-menu").filter({ hasText: "Log Explorer" });
  await expect(menu.getByText("Log Explorer", { exact: true })).toBeVisible();
  // A core item of the same menu, so the check below looks at a menu that lists core items at all.
  await expect(menu.getByText("Relations", { exact: true })).toBeVisible();
  await expect(menu.getByText("Log Viewer", { exact: true })).toHaveCount(0);
});
