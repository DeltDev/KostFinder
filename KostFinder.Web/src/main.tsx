import { client } from "@/api/client.gen";
import { I18nProvider } from "@/i18n";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { RouterProvider } from "@tanstack/react-router";
import ReactDOM from "react-dom/client";
import { getRouter } from "./router";

if (import.meta.env.VITE_API_BASE_URL) {
  client.setConfig({
    baseUrl: import.meta.env.VITE_API_BASE_URL,
    credentials: "include",
  });
} else {
  client.setConfig({ credentials: "include" });
}

const queryClient = new QueryClient();
const router = getRouter();

const rootElement = document.getElementById("app")!;

if (!rootElement.innerHTML) {
  const root = ReactDOM.createRoot(rootElement);
  root.render(
    <QueryClientProvider client={queryClient}>
      <I18nProvider>
        <RouterProvider router={router} />
      </I18nProvider>
    </QueryClientProvider>,
  );
}
