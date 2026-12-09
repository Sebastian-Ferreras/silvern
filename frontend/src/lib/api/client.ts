import createClient, { type Middleware } from "openapi-fetch";

import { getStoredSession } from "@/lib/auth/session-storage";
import { API_URL } from "@/lib/config";

import type { paths } from "./schema";

const authMiddleware: Middleware = {
  onRequest({ request }) {
    const session = getStoredSession();
    if (session) request.headers.set("Authorization", `Bearer ${session.token}`);
    return request;
  },
};

export const apiClient = createClient<paths>({ baseUrl: API_URL });
apiClient.use(authMiddleware);
