import { postApiAuthLoginMutation } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { getErrorMessage } from "@/lib/error";
import { cn } from "@/lib/utils";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { Image as ImageIcon, Loader2 } from "lucide-react";
import { useForm } from "react-hook-form";
import { z } from "zod";

const loginSchema = z.object({
  email: z.email("Please enter a valid email address."),
  password: z
    .string()
    .min(1, "Password is required.")
    .min(6, "Password must be at least 6 characters."),
});

export type LoginFormValues = z.infer<typeof loginSchema>;

export interface LoginFormProps {
  redirectTo?: string;
  className?: string;
}

function AppleIcon(props: React.ComponentProps<"svg">) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="currentColor"
      aria-hidden="true"
      {...props}
    >
      <path d="M18.71 19.5c-.83 1.24-1.71 2.45-3.05 2.47-1.34.03-1.77-.79-3.29-.79-1.53 0-2 .77-3.27.82-1.31.05-2.3-1.32-3.14-2.53C4.25 17 2.94 12.45 4.7 9.39c.87-1.52 2.43-2.48 4.12-2.51 1.28-.02 2.5.87 3.29.87.78 0 2.26-1.07 3.81-.91.65.03 2.47.26 3.64 1.98-.09.06-2.17 1.28-2.15 3.81.03 3.02 2.65 4.03 2.68 4.04-.03.07-.42 1.44-1.38 2.83M15.97 6.85c.66-.8 1.11-1.92.99-3.04-.96.04-2.12.64-2.8 1.44-.59.69-1.11 1.83-.97 2.91 1.07.08 2.12-.55 2.78-1.31Z" />
    </svg>
  );
}

function GoogleIcon(props: React.ComponentProps<"svg">) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="currentColor"
      aria-hidden="true"
      {...props}
    >
      <path d="M12.48 10.92v3.28h7.84c-.24 1.84-.853 3.187-1.787 4.133-1.147 1.147-2.933 2.4-6.053 2.4-4.827 0-8.6-3.893-8.6-8.72s3.773-8.72 8.6-8.72c2.6 0 4.507 1.027 5.907 2.347l2.307-2.307C18.747 1.44 16.133 0 12.48 0 5.867 0 .307 5.387.307 12s5.56 12 12.173 12c3.573 0 6.267-1.173 8.373-3.36 2.16-2.16 2.84-5.213 2.84-7.667 0-.76-.053-1.467-.173-2.053H12.48z" />
    </svg>
  );
}

function MetaIcon(props: React.ComponentProps<"svg">) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="currentColor"
      aria-hidden="true"
      {...props}
    >
      <path d="M16.92 6.5c-1.88 0-3.54 1.05-4.92 2.87C10.62 7.55 8.96 6.5 7.08 6.5 3.86 6.5 1.5 9.12 1.5 12.5s2.36 6 5.58 6c1.88 0 3.54-1.05 4.92-2.87 1.38 1.82 3.04 2.87 4.92 2.87 3.22 0 5.58-2.62 5.58-6s-2.36-6-5.58-6zm-9.84 9.9c-2.07 0-3.48-1.74-3.48-3.9s1.41-3.9 3.48-3.9c1.55 0 2.87.97 3.84 2.49-1.01 1.55-2.3 2.91-3.84 2.91zm9.84 0c-1.54 0-2.83-1.36-3.84-2.91.97-1.52 2.29-2.49 3.84-2.49 2.07 0 3.48 1.74 3.48 3.9s-1.41 3.9-3.48 3.9z" />
    </svg>
  );
}

export function LoginForm({
  redirectTo = "/",
  className,
}: LoginFormProps) {
  const navigate = useNavigate();
  const auth = useAuth();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  });

  const loginMutation = useMutation({
    ...postApiAuthLoginMutation(),
    onSuccess: (data) => {
      if (data?.accessToken && data?.user) {
        auth.login(data.accessToken, data.refreshToken ?? "", data.user);
        toast.add({
          title: "Sign In Successful",
          description: `Welcome back, ${data.user.fullName || data.user.email}!`,
          type: "success",
        });
        navigate({ to: redirectTo });
      } else {
        toast.add({
          title: "Sign In Failed",
          description:
            "Invalid authentication response received from the server.",
          type: "error",
        });
      }
    },
    onError: (err) => {
      toast.add({
        title: "Sign In Failed",
        description: getErrorMessage(
          err,
          "Invalid email or password. Please verify your credentials and try again.",
        ),
        type: "error",
      });
    },
  });

  const onSubmit = (values: LoginFormValues) => {
    loginMutation.mutate({
      body: {
        email: values.email.trim(),
        password: values.password,
      },
    });
  };

  return (
    <div className={cn("flex flex-col gap-6", className)}>
      <Card className="overflow-hidden p-0 py-0 ring-1 ring-border shadow-sm">
        <CardContent className="grid p-0 md:grid-cols-2">
          {/* Left Column: Form */}
          <form
            onSubmit={handleSubmit(onSubmit)}
            noValidate
            className="flex flex-col justify-center gap-6 p-6 md:p-8"
          >
            <div className="flex flex-col items-center gap-1.5 text-center">
              <h1 className="text-2xl font-bold tracking-tight">
                Welcome back
              </h1>
              <p className="text-sm text-muted-foreground text-balance">
                Login to your KostFinder account
              </p>
            </div>

            <FieldGroup className="gap-4">
              <Field data-invalid={!!errors.email}>
                <FieldLabel htmlFor="email">Email</FieldLabel>
                <Input
                  id="email"
                  type="email"
                  placeholder="m@example.com"
                  disabled={loginMutation.isPending}
                  aria-invalid={!!errors.email}
                  autoComplete="email"
                  autoFocus
                  {...register("email")}
                />
                {errors.email?.message && (
                  <FieldError errors={[{ message: errors.email.message }]} />
                )}
              </Field>

              <Field data-invalid={!!errors.password}>
                <div className="flex items-center justify-between">
                  <FieldLabel htmlFor="password">Password</FieldLabel>
                  <a
                    href="#"
                    onClick={(e) => e.preventDefault()}
                    className="ml-auto text-sm text-muted-foreground underline-offset-4 hover:underline hover:text-primary"
                  >
                    Forgot your password?
                  </a>
                </div>
                <Input
                  id="password"
                  type="password"
                  disabled={loginMutation.isPending}
                  aria-invalid={!!errors.password}
                  autoComplete="current-password"
                  {...register("password")}
                />
                {errors.password?.message && (
                  <FieldError errors={[{ message: errors.password.message }]} />
                )}
              </Field>

              <Button
                type="submit"
                className="w-full bg-primary font-medium text-primary-foreground hover:bg-primary/90"
                disabled={loginMutation.isPending}
              >
                {loginMutation.isPending ? (
                  <>
                    <Loader2 className="animate-spin" data-icon="inline-start" />
                    Signing in...
                  </>
                ) : (
                  "Login"
                )}
              </Button>

              <div className="relative text-center text-xs after:absolute after:inset-0 after:top-1/2 after:z-0 after:flex after:items-center after:border-t after:border-border">
                <span className="relative z-10 bg-card px-2 text-muted-foreground">
                  Or continue with
                </span>
              </div>

              <div className="grid grid-cols-3 gap-3">
                <Button
                  variant="outline"
                  type="button"
                  className="w-full"
                  aria-label="Login with Apple"
                >
                  <AppleIcon className="size-4" />
                </Button>
                <Button
                  variant="outline"
                  type="button"
                  className="w-full"
                  aria-label="Login with Google"
                >
                  <GoogleIcon className="size-4" />
                </Button>
                <Button
                  variant="outline"
                  type="button"
                  className="w-full"
                  aria-label="Login with Meta"
                >
                  <MetaIcon className="size-4" />
                </Button>
              </div>

              <div className="text-center text-sm text-muted-foreground">
                Don&apos;t have an account?{" "}
                <a
                  href="#"
                  onClick={(e) => e.preventDefault()}
                  className="text-foreground underline underline-offset-4 hover:text-primary"
                >
                  Sign up
                </a>
              </div>
            </FieldGroup>
          </form>

          {/* Right Column: Visual Graphic Placeholder matching screenshot */}
          <div className="relative hidden md:flex items-center justify-center bg-muted/40 p-10 border-l border-border/40">
            <div className="relative flex items-center justify-center">
              <svg
                className="size-48 text-muted-foreground/30"
                viewBox="0 0 200 200"
                fill="none"
                xmlns="http://www.w3.org/2000/svg"
              >
                <circle
                  cx="100"
                  cy="100"
                  r="75"
                  stroke="currentColor"
                  strokeWidth="1"
                />
                <circle
                  cx="100"
                  cy="100"
                  r="52"
                  stroke="currentColor"
                  strokeWidth="1"
                />
                <line
                  x1="100"
                  y1="20"
                  x2="100"
                  y2="180"
                  stroke="currentColor"
                  strokeWidth="1"
                />
                <line
                  x1="20"
                  y1="100"
                  x2="180"
                  y2="100"
                  stroke="currentColor"
                  strokeWidth="1"
                />
                <line
                  x1="43.43"
                  y1="43.43"
                  x2="156.57"
                  y2="156.57"
                  stroke="currentColor"
                  strokeWidth="1"
                />
                <line
                  x1="43.43"
                  y1="156.57"
                  x2="156.57"
                  y2="43.43"
                  stroke="currentColor"
                  strokeWidth="1"
                />
              </svg>
              <div className="absolute flex size-12 items-center justify-center rounded-full bg-background/90 border border-border shadow-xs text-muted-foreground">
                <ImageIcon className="size-5" />
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      <p className="text-balance text-center text-xs text-muted-foreground">
        By clicking continue, you agree to our{" "}
        <a
          href="#"
          onClick={(e) => e.preventDefault()}
          className="underline underline-offset-4 hover:text-primary"
        >
          Terms of Service
        </a>{" "}
        and{" "}
        <a
          href="#"
          onClick={(e) => e.preventDefault()}
          className="underline underline-offset-4 hover:text-primary"
        >
          Privacy Policy
        </a>
        .
      </p>
    </div>
  );
}
