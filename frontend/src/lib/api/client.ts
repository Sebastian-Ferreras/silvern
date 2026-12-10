import createClient, { type Middleware } from "openapi-fetch";

import { expireSession, getStoredSession } from "@/lib/auth/session-storage";
import { API_URL } from "@/lib/config";

import type { paths } from "./schema";

const UNAUTHORIZED_STATUS = 401;

const authMiddleware: Middleware = {
  onRequest({ request }) {
    const session = getStoredSession();
    if (session) request.headers.set("Authorization", `Bearer ${session.token}`);
    return request;
  },
};

const unauthorizedMiddleware: Middleware = {
  onResponse({ response }) {
    // Sin sesion guardada el 401 es de credenciales incorrectas en el login y no debe cerrar nada
    if (response.status === UNAUTHORIZED_STATUS && getStoredSession()) expireSession();
    return response;
  },
};

export const apiClient = createClient<paths>({ baseUrl: API_URL });
apiClient.use(authMiddleware);
apiClient.use(unauthorizedMiddleware);
