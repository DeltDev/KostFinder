import { defineConfig } from "@hey-api/openapi-ts";

export default defineConfig({
  input: "../KostFinder.API/swagger.json",
  output: "src/api",
  plugins: [
    "@hey-api/client-fetch",
    "@hey-api/typescript",
    "@hey-api/sdk",
    "@tanstack/react-query",
  ],
});
