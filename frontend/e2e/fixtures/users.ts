import { randomUUID } from "node:crypto";

import type { APIRequestContext } from "@playwright/test";

const API_URL = "http://localhost:5052";
const TEST_NAME = "Usuario Prueba";
const TEST_PASSWORD = "Clave1234";

export type TestUser = {
  name: string;
  email: string;
  password: string;
};

export async function registerUser(request: APIRequestContext): Promise<TestUser> {
  const user: TestUser = {
    name: TEST_NAME,
    email: `e2e-${randomUUID()}@silvern.test`,
    password: TEST_PASSWORD,
  };

  const response = await request.post(`${API_URL}/api/auth/register`, { data: user });
  if (!response.ok()) {
    throw new Error(`No se pudo registrar el usuario de prueba: ${response.status()}`);
  }

  return user;
}
