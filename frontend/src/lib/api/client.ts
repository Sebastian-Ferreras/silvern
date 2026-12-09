import createClient from "openapi-fetch";

import { API_URL } from "@/lib/config";

import type { paths } from "./schema";

export const apiClient = createClient<paths>({ baseUrl: API_URL });
