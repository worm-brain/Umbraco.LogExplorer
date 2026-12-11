import type { Client } from "../api/client/index.js";

/**
 * The parts of the backoffice auth context (`UMB_AUTH_CONTEXT`) that configure an API client.
 * Declared here rather than imported, so the check below typechecks against every supported
 * `@umbraco-cms/backoffice`, including the 17.0.0 floor, which has no `configureClient`.
 */
export interface ApiClientAuthSource {
  /** The base URL, credentials mode and token getter of the Management API (every major). */
  getOpenApiConfiguration(): {
    readonly base?: string;
    readonly credentials?: "include" | "omit" | "same-origin";
    readonly token: () => Promise<string | undefined>;
  };
  /** Configures a generated client for the running backoffice (17.3 and later, every 18 and 19). */
  configureClient?(client: Client): void;
}

/**
 * Points the package's generated Management API client at the backoffice, signed in as the current
 * user, on every supported Umbraco version from one bundle (ADR 0031, spike planning#93).
 *
 * Where the auth context has `configureClient` (17.3+, 18 and 19) it does the work: it sets the
 * base URL and the right auth for the running major (the token placeholder header on 17 and 18,
 * the session cookie alone on 19) and binds core's default response interceptors. On 17.0 to 17.2
 * the client is configured from `getOpenApiConfiguration()` instead. `auth` is never left out on
 * its own: cookie-only requests get a 401 from 17 and 18.
 *
 * @param authContext - The backoffice auth context.
 * @param client - The generated client to configure.
 * @returns Which path configured the client: `"configureClient"` or `"openApiConfiguration"`.
 */
export function configureApiClient(
  authContext: ApiClientAuthSource,
  client: Client,
): "configureClient" | "openApiConfiguration" {
  // Structural check: the method exists on the running backoffice, whatever the typings say.
  if (typeof authContext.configureClient === "function") {
    authContext.configureClient(client);
    return "configureClient";
  }

  const config = authContext.getOpenApiConfiguration();
  client.setConfig({
    auth: config.token,
    baseUrl: config.base ?? "",
    credentials: config.credentials ?? "same-origin",
  });
  return "openApiConfiguration";
}
