import { beforeEach, describe, expect, it, vi } from "vitest";
import { useTheme } from "./use-theme";

const STORAGE_KEY = "vite-ui-theme";

let systemPrefersDark = false;

function stubMatchMedia() {
  vi.spyOn(window, "matchMedia").mockImplementation(
    (query: string) =>
      ({
        matches:
          systemPrefersDark && query.includes("(prefers-color-scheme: dark)"),
        media: query,
        onchange: null,
        addEventListener: () => {},
        removeEventListener: () => {},
        addListener: () => {},
        removeListener: () => {},
        dispatchEvent: () => false,
      }) as unknown as MediaQueryList,
  );
}

function storedState() {
  const raw = window.localStorage.getItem(STORAGE_KEY);
  return raw ? (JSON.parse(raw) as { state: { theme: string } }) : null;
}

beforeEach(() => {
  systemPrefersDark = false;
  stubMatchMedia();
  document.documentElement.className = "";
  useTheme.setState({ theme: "system" });
});

describe("useTheme", () => {
  it("applies an explicit light theme to <html>", () => {
    useTheme.getState().setTheme("light");

    expect(useTheme.getState().theme).toBe("light");
    expect(document.documentElement.classList.contains("light")).toBe(true);
    expect(document.documentElement.classList.contains("dark")).toBe(false);
  });

  it("applies an explicit dark theme to <html>", () => {
    useTheme.getState().setTheme("dark");

    expect(useTheme.getState().theme).toBe("dark");
    expect(document.documentElement.classList.contains("dark")).toBe(true);
    expect(document.documentElement.classList.contains("light")).toBe(false);
  });

  it("follows the OS preference while the theme is system", () => {
    systemPrefersDark = true;
    useTheme.getState().setTheme("system");

    expect(useTheme.getState().theme).toBe("system");
    expect(document.documentElement.classList.contains("dark")).toBe(true);

    systemPrefersDark = false;
    useTheme.getState().setTheme("system");

    expect(document.documentElement.classList.contains("light")).toBe(true);
    expect(document.documentElement.classList.contains("dark")).toBe(false);
  });

  it("cycles light -> dark -> system", () => {
    systemPrefersDark = true;
    useTheme.getState().setTheme("light");

    useTheme.getState().toggleTheme();
    expect(useTheme.getState().theme).toBe("dark");
    expect(document.documentElement.classList.contains("dark")).toBe(true);

    useTheme.getState().toggleTheme();
    expect(useTheme.getState().theme).toBe("system");
    expect(document.documentElement.classList.contains("dark")).toBe(true);
  });

  it("toggles from system to the opposite of the active class", () => {
    systemPrefersDark = true;
    useTheme.getState().setTheme("system");
    expect(document.documentElement.classList.contains("dark")).toBe(true);

    useTheme.getState().toggleTheme();
    expect(useTheme.getState().theme).toBe("light");
    expect(document.documentElement.classList.contains("light")).toBe(true);
  });

  it("toggles from system to dark when the page is currently light", () => {
    systemPrefersDark = false;
    useTheme.getState().setTheme("system");

    useTheme.getState().toggleTheme();
    expect(useTheme.getState().theme).toBe("dark");
    expect(document.documentElement.classList.contains("dark")).toBe(true);
  });

  it("persists the selected theme", () => {
    useTheme.getState().setTheme("dark");

    expect(storedState()?.state.theme).toBe("dark");
  });

  it("re-applies the system theme when the OS preference changes", async () => {
    // The change listener is registered once at module load, so this test
    // imports a fresh copy of the store with a matchMedia stub it controls.
    vi.resetModules();
    const listeners = new Set<() => void>();

    vi.spyOn(window, "matchMedia").mockImplementation(
      (query: string) =>
        ({
          matches:
            systemPrefersDark && query.includes("(prefers-color-scheme: dark)"),
          media: query,
          onchange: null,
          addEventListener: (_: string, listener: () => void) => {
            listeners.add(listener);
          },
          removeEventListener: (_: string, listener: () => void) => {
            listeners.delete(listener);
          },
          addListener: () => {},
          removeListener: () => {},
          dispatchEvent: () => false,
        }) as unknown as MediaQueryList,
    );

    const { useTheme: freshTheme } = await import("./use-theme");
    freshTheme.setState({ theme: "system" });
    document.documentElement.className = "";

    systemPrefersDark = true;
    listeners.forEach((listener) => listener());

    expect(document.documentElement.classList.contains("dark")).toBe(true);

    freshTheme.getState().setTheme("light");
    systemPrefersDark = false;
    listeners.forEach((listener) => listener());

    expect(document.documentElement.classList.contains("light")).toBe(true);
    expect(listeners.size).toBeGreaterThan(0);
  });
});
