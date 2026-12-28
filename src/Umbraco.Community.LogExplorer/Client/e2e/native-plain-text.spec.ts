// Native mode's plain-text search follows the core Log Viewer of the site's Umbraco (ADR 0013,
// ADR 0031): case-sensitive on 17, ignoring case on 18.4 and later (the 18 sample site runs 18.4)
// and on 19. The files source holds the log generator's "HTTP GET ... responded ..." scenario lines.
import { openExplorer, searchView } from "./support/explorer.js";
import { expect, test } from "./support/test.js";

/** A word in the scenario lines, in a capitalisation that no logged message uses. */
const MIXED_CASE_WORD = "rESPONDED";

test("plain text in native mode finds a lower-case word", async ({ page }) => {
  await openExplorer(page, "search", { range: "24h", native: "responded" });

  await expect(searchView(page).rows.first()).toContainText("responded");
});

test("plain text in native mode matches case as the site's core Log Viewer does", async ({ page, site }) => {
  await openExplorer(page, "search", { range: "24h", native: MIXED_CASE_WORD });

  if (site.major === 17) {
    await expect(page.getByText("No entries match. Remove a filter or widen the time range.")).toBeVisible();
    await expect(searchView(page).rows).toHaveCount(0);
  } else {
    await expect(searchView(page).rows.first()).toContainText("responded");
  }
});
