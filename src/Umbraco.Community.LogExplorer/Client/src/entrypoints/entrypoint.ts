import type { UmbEntryPointOnInit, UmbEntryPointOnUnload } from "@umbraco-cms/backoffice/extension-api";
import { UMB_AUTH_CONTEXT } from "@umbraco-cms/backoffice/auth";
import { client } from "../api/client.gen.js";
import { hideCoreLogViewerIfConfigured, loadSettings } from "../settings/settings.js";
import { configureApiClient } from "./configure-api-client.js";

/**
 * Backoffice entry point for Log Explorer.
 *
 * Runs once when the backoffice loads the package bundle. It points the generated Management API
 * client (`src/api`, from the `log-explorer` OpenAPI document) at the backoffice's base URL and
 * auth, so every call is made as the signed-in user on any supported major (`configureApiClient`,
 * ADR 0031). It then reads `GET /settings` and removes the core Log Viewer menu item when
 * `HideCoreLogViewer` is on (ADR 0007, ADR 0011).
 *
 * @param host - The backoffice host element, used to consume the auth context.
 * @param extensionRegistry - The extension registry the core menu item is excluded from.
 */
export const onInit: UmbEntryPointOnInit = (host, extensionRegistry) => {
  let settingsRequested = false;
  host.consumeContext(UMB_AUTH_CONTEXT, (authContext) => {
    if (!authContext) return;
    configureApiClient(authContext, client);

    // The settings request needs the configured client, so it waits for the auth context; the
    // flag stops a re-provided context from fetching twice. `exclude` also removes an item that is
    // already registered, so the menu updates even if it rendered before the response arrived.
    if (settingsRequested) return;
    settingsRequested = true;
    void loadSettings().then((settings) => hideCoreLogViewerIfConfigured(settings, extensionRegistry));
  });
};

/**
 * Called when the backoffice unloads the package. The entry point holds no resources, so there
 * is nothing to release; the backoffice's entry-point module type requires the export.
 *
 * @param _host - The backoffice host element.
 * @param _extensionRegistry - The extension registry.
 */
export const onUnload: UmbEntryPointOnUnload = (_host, _extensionRegistry) => {};
