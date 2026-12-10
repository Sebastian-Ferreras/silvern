import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Evita que next dev regenere AGENTS.md con instrucciones genericas
  agentRules: false,
  cacheComponents: true,
  partialPrefetching: true,
  experimental: { agentUpgrade: false },
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
};

export default nextConfig;
