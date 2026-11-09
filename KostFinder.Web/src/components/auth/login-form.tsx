import { postApiAuthLoginMutation } from "@/api/@tanstack/react-query.gen";
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { useAuth } from "@/lib/auth";
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { AlertCircle, Eye, EyeOff, Loader2, LogIn } from "lucide-react";
import React, { useState } from "react";

export interface LoginFormProps {
  redirectTo?: string;
}

export function LoginForm({ redirectTo = "/" }: LoginFormProps) {
  const navigate = useNavigate();
  const auth = useAuth();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [rememberMe, setRememberMe] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [validationErrors, setValidationErrors] = useState<{
    email?: string;
    password?: string;
  }>({});
  const [apiError, setApiError] = useState<string | null>(null);

  const loginMutation = useMutation({
    ...postApiAuthLoginMutation(),
    onSuccess: (data) => {
      if (data?.accessToken && data?.user) {
        auth.login(data.accessToken, data.user);
        navigate({ to: redirectTo });
      } else {
        setApiError(
          "Invalid authentication response received from the server.",
        );
      }
    },
    onError: (err: any) => {
      const serverMessage =
        err?.message ||
        err?.detail ||
        (Array.isArray(err?.errors) ? err.errors.join(", ") : null);

      setApiError(
        serverMessage ||
          "Invalid email or password. Please verify your credentials and try again.",
      );
    },
  });

  const validate = (): boolean => {
    const errors: { email?: string; password?: string } = {};

    if (!email.trim()) {
      errors.email = "Email is required.";
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      errors.email = "Please enter a valid email address.";
    }

    if (!password) {
      errors.password = "Password is required.";
    } else if (password.length < 6) {
      errors.password = "Password must be at least 6 characters.";
    }

    setValidationErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setApiError(null);

    if (!validate()) {
      return;
    }

    loginMutation.mutate({
      body: {
        email: email.trim(),
        password,
      },
    });
  };

  return (
    <form onSubmit={handleSubmit} noValidate className="w-full max-w-md">
      <Card>
        <CardHeader>
          <CardTitle>Sign In</CardTitle>
          <CardDescription>
            Enter your email and password to access your account
          </CardDescription>
        </CardHeader>

        <CardContent>
          <div className="flex flex-col gap-4">
            {apiError && (
              <Alert variant="destructive">
                <AlertCircle />
                <AlertTitle>Sign In Failed</AlertTitle>
                <AlertDescription>{apiError}</AlertDescription>
              </Alert>
            )}

            <FieldGroup>
              <Field data-invalid={!!validationErrors.email}>
                <FieldLabel htmlFor="email">Email</FieldLabel>
                <Input
                  id="email"
                  type="email"
                  placeholder="name@company.com"
                  value={email}
                  onChange={(e) => {
                    setEmail(e.target.value);
                    if (validationErrors.email) {
                      setValidationErrors((prev) => ({
                        ...prev,
                        email: undefined,
                      }));
                    }
                  }}
                  disabled={loginMutation.isPending}
                  aria-invalid={!!validationErrors.email}
                  autoComplete="email"
                  autoFocus
                />
                {validationErrors.email && (
                  <FieldError errors={[{ message: validationErrors.email }]} />
                )}
              </Field>

              <Field data-invalid={!!validationErrors.password}>
                <div className="flex items-center justify-between">
                  <FieldLabel htmlFor="password">Password</FieldLabel>
                </div>
                <div className="relative">
                  <Input
                    id="password"
                    type={showPassword ? "text" : "password"}
                    placeholder="Enter your password"
                    value={password}
                    onChange={(e) => {
                      setPassword(e.target.value);
                      if (validationErrors.password) {
                        setValidationErrors((prev) => ({
                          ...prev,
                          password: undefined,
                        }));
                      }
                    }}
                    disabled={loginMutation.isPending}
                    aria-invalid={!!validationErrors.password}
                    autoComplete="current-password"
                    className="pr-10"
                  />
                  <button
                    type="button"
                    onClick={() => setShowPassword((prev) => !prev)}
                    className="absolute right-2.5 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground transition-colors"
                    tabIndex={-1}
                    aria-label={
                      showPassword ? "Hide password" : "Show password"
                    }
                  >
                    {showPassword ? (
                      <EyeOff className="size-4" />
                    ) : (
                      <Eye className="size-4" />
                    )}
                  </button>
                </div>
                {validationErrors.password && (
                  <FieldError
                    errors={[{ message: validationErrors.password }]}
                  />
                )}
              </Field>

              <div className="flex items-center justify-between text-sm">
                <label className="flex items-center gap-2 cursor-pointer select-none">
                  <Checkbox
                    checked={rememberMe}
                    onCheckedChange={(checked) =>
                      setRememberMe(checked === true)
                    }
                  />
                  <span className="text-muted-foreground text-xs font-medium">
                    Remember me
                  </span>
                </label>

                <button
                  type="button"
                  className="text-xs text-primary hover:underline underline-offset-4"
                  onClick={() =>
                    alert(
                      "Password reset can be requested through your system administrator.",
                    )
                  }
                >
                  Forgot password?
                </button>
              </div>
            </FieldGroup>
          </div>
        </CardContent>

        <CardFooter>
          <Button
            type="submit"
            className="w-full"
            disabled={loginMutation.isPending}
          >
            {loginMutation.isPending ? (
              <>
                <Loader2 className="animate-spin" data-icon="inline-start" />
                Signing in...
              </>
            ) : (
              <>
                <LogIn data-icon="inline-start" />
                Sign In
              </>
            )}
          </Button>
        </CardFooter>
      </Card>
    </form>
  );
}
