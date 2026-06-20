import type { NextConfig } from "next";

// In development the browser calls same-origin /api/* and the Next dev server
// proxies those requests to the backend, avoiding CORS. Override the target with
// the API_PROXY_TARGET env var. In production, set NEXT_PUBLIC_API_BASE_URL
// instead and call the API directly.
const apiTarget = process.env.API_PROXY_TARGET ?? "http://localhost:5216";

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: "/api/:path*",
        destination: `${apiTarget}/api/:path*`,
      },
    ];
  },
};

export default nextConfig;
