import type { APIRequestContext, APIResponse } from "@playwright/test";

import { API_URL } from "../constants";
import type { TestUser } from "./users";

export type TestSession = {
  token: string;
  expiresAt: string;
  user: { id: number; name: string; email: string };
};

export type PaymentMethod = "Cash" | "Card" | "Transfer";

async function expectOk(response: APIResponse, action: string) {
  if (!response.ok()) throw new Error(`No se pudo ${action}: ${response.status()}`);
}

export async function loginUser(request: APIRequestContext, user: TestUser): Promise<TestSession> {
  const response = await request.post(`${API_URL}/api/auth/login`, {
    data: { email: user.email, password: user.password },
  });
  await expectOk(response, "iniciar sesión con el usuario de prueba");
  return (await response.json()) as TestSession;
}

export async function createCategory(request: APIRequestContext, session: TestSession, name: string) {
  const response = await request.post(`${API_URL}/api/categories`, {
    data: { name },
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, `crear la categoría ${name}`);
  return (await response.json()) as { id: number; name: string };
}

export async function createExpense(
  request: APIRequestContext,
  session: TestSession,
  expense: { categoryId: number; amount: number; date: string; description: string; paymentMethod?: PaymentMethod },
) {
  const response = await request.post(`${API_URL}/api/expenses`, {
    data: { paymentMethod: "Cash", ...expense },
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "crear el gasto");
  return (await response.json()) as { id: number };
}

export async function deleteCategory(request: APIRequestContext, session: TestSession, id: number) {
  const response = await request.delete(`${API_URL}/api/categories/${id}`, {
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "eliminar la categoría");
}

export async function deleteExpense(request: APIRequestContext, session: TestSession, id: number) {
  const response = await request.delete(`${API_URL}/api/expenses/${id}`, {
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "eliminar el gasto");
}

export async function createIncome(
  request: APIRequestContext,
  session: TestSession,
  income: { amount: number; date: string; source: string; description?: string },
) {
  const response = await request.post(`${API_URL}/api/incomes`, {
    data: income,
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "crear el ingreso");
  return (await response.json()) as { id: number };
}

export async function deleteIncome(request: APIRequestContext, session: TestSession, id: number) {
  const response = await request.delete(`${API_URL}/api/incomes/${id}`, {
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "eliminar el ingreso");
}

export async function createBudget(
  request: APIRequestContext,
  session: TestSession,
  budget: { categoryId: number; year: number; month: number; limitAmount: number },
) {
  const response = await request.post(`${API_URL}/api/budgets`, {
    data: budget,
    headers: { Authorization: `Bearer ${session.token}` },
  });
  await expectOk(response, "crear el presupuesto");
  return (await response.json()) as { id: number };
}
