import { mkdirSync } from "node:fs";
import path from "node:path";
import { defineConfig, devices } from "@playwright/test";

import { API_PORT, API_URL, WEB_URL } from "./constants";

const START_TIMEOUT_MS = 180_000;
// next dev compila cada ruta la primera vez que se pide y con varios workers supera los 5 s por defecto
const EXPECT_TIMEOUT_MS = 15_000;
const E2E_JWT_KEY = "e2e-only-jwt-key-with-at-least-32-characters";
const E2E_PERMIT_LIMIT = "10000";

const dataDir = path.join(__dirname, ".data");
mkdirSync(dataDir, { recursive: true });
const databasePath = path.join(dataDir, `e2e-${Date.now()}.db`);
// el reporte va junto a los del backend en Reports de la raiz del repo
const reportDir = path.join(__dirname, "..", "..", "Reports", "e2e");

export default defineConfig({
  testDir: __dirname,
  testMatch: "**/*.spec.ts",
  outputDir: path.join(__dirname, "..", "test-results"),
  reporter: [["list"], ["html", { open: "never", outputFolder: reportDir }]],
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 1 : 0,
  expect: { timeout: EXPECT_TIMEOUT_MS },
  use: {
    baseURL: WEB_URL,
    trace: "retain-on-failure",
    screenshot: "only-on-failure",
  },
  projects: [{ name: "chromium", use: { ...devices["Desktop Chrome"] } }],
  webServer: [
    {
      command: "dotnet run --project ../backend/Silvern.Api --no-launch-profile",
      cwd: path.join(__dirname, ".."),
      port: API_PORT,
      timeout: START_TIMEOUT_MS,
      reuseExistingServer: false,
      env: {
        ASPNETCORE_URLS: API_URL,
        ConnectionStrings__DefaultConnection: `Data Source=${databasePath}`,
        Seed__Enabled: "false",
        Jwt__Key: E2E_JWT_KEY,
        RateLimiting__Auth__PermitLimit: E2E_PERMIT_LIMIT,
      },
    },
    {
      command: "npm run dev",
      cwd: path.join(__dirname, ".."),
      url: WEB_URL,
      timeout: START_TIMEOUT_MS,
      reuseExistingServer: !process.env.CI,
      env: { NEXT_PUBLIC_API_URL: API_URL },
    },
  ],
});
