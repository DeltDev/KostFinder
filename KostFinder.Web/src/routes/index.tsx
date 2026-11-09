import { useQuery } from "@tanstack/react-query";
import { createFileRoute } from "@tanstack/react-router";
import { getWeatherForecastOptions } from "../api/@tanstack/react-query.gen";

export const Route = createFileRoute("/")({ component: Home });

function Home() {
  const {
    data: forecasts,
    isLoading,
    error,
  } = useQuery({
    ...getWeatherForecastOptions(),
  });

  return (
    <div className="p-8 space-y-4">
      <h1 className="text-3xl font-bold tracking-tight">KostFinder</h1>
      <p className="text-muted-foreground">
        API SDK generated via Hey API with TanStack Query.
      </p>

      <div className="rounded-lg border p-4">
        <h2 className="font-semibold text-lg mb-2">
          Weather Forecast (Sample API)
        </h2>
        {isLoading && (
          <p className="text-sm text-gray-500">Loading forecast data...</p>
        )}
        {error && (
          <p className="text-sm text-red-500">
            Error loading API: {error.message}
          </p>
        )}
        {forecasts && (
          <ul className="space-y-1 text-sm">
            {forecasts.map((f, i) => (
              <li key={i}>
                {f.date}: {f.temperatureC}°C ({f.temperatureF}°F) - {f.summary}
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
