import { fileURLToPath } from "node:url";
import { defineConfig } from "vitest/config";

export default defineConfig({
  resolve: {
    alias: {
      "@": fileURLToPath(new URL("./src", import.meta.url)),
      "#": fileURLToPath(new URL("./src", import.meta.url)),
    },
  },
  test: {
    environment: "jsdom",
    globals: false,
    setupFiles: ["./src/test/setup.ts"],
    include: ["src/**/*.test.{ts,tsx}"],
    exclude: ["src/api/**", "node_modules/**", "dist/**"],
    restoreMocks: true,
    coverage: {
      provider: "v8",
      reporter: ["text", "html", "lcov"],
      include: [
        "src/lib/**",
        "src/hooks/**",
        "src/components/{auth,kosts,manage,rooms}/**",
      ],
      exclude: [
        "src/api/**",
        "src/components/ui/**",
        "src/**/mock-*.ts",
        "src/**/*.test.*",
        "src/**/*.schema.ts",
        "src/test/**",
        "src/routeTree.gen.ts",
      ],
    },
  },
});
