import type { APIRequestContext, Page } from "@playwright/test";

import { loginUser, type TestSession } from "./api";
import { registerUser } from "./users";

const SESSION_STORAGE_KEY = "silvern.session";

export async function signInNewUser(page: Page, request: APIRequestContext): Promise<TestSession> {
  const user = await registerUser(request);
  const session = await loginUser(request, user);

  await page.addInitScript(
    ({ key, value }) => window.localStorage.setItem(key, JSON.stringify(value)),
    { key: SESSION_STORAGE_KEY, value: session },
  );

  return session;
}
