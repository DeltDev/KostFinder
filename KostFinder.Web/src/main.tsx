import { client } from "@/api/client.gen";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { RouterProvider } from "@tanstack/react-router";
import ReactDOM from "react-dom/client";
import { getRouter } from "./router";

if (import.meta.env.VITE_API_BASE_URL) {
  client.setConfig({ baseUrl: import.meta.env.VITE_API_BASE_URL });
}

const queryClient = new QueryClient();
const router = getRouter();

const rootElement = document.getElementById("app")!;

if (!rootElement.innerHTML) {
  const root = ReactDOM.createRoot(rootElement);
  root.render(
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={router} />
    </QueryClientProvider>,
  );
}
