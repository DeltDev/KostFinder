import { postApiAuthLoginMutation } from "@/api/@tanstack/react-query.gen";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { Eye, EyeOff, Loader2, LogIn } from "lucide-react";
import { useState } from "react";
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
}

export function LoginForm({ redirectTo = "/" }: LoginFormProps) {
  const navigate = useNavigate();
  const auth = useAuth();
  const [showPassword, setShowPassword] = useState(false);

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
        auth.login(data.accessToken, data.user);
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
    onError: (err: any) => {
      const serverMessage =
        err?.message ||
        err?.detail ||
        (Array.isArray(err?.errors) ? err.errors.join(", ") : null) ||
        "Invalid email or password. Please verify your credentials and try again.";

      toast.add({
        title: "Sign In Failed",
        description: serverMessage,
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
    <form
      onSubmit={handleSubmit(onSubmit)}
      noValidate
      className="w-full max-w-md"
    >
      <Card>
        <CardHeader>
          <CardTitle>Sign In</CardTitle>
          <CardDescription>
            Enter your email and password to access your account
          </CardDescription>
        </CardHeader>

        <CardContent>
          <FieldGroup>
            <Field data-invalid={!!errors.email}>
              <FieldLabel htmlFor="email">Email</FieldLabel>
              <Input
                id="email"
                type="email"
                placeholder="name@company.com"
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
              </div>
              <InputGroup>
                <InputGroupInput
                  id="password"
                  type={showPassword ? "text" : "password"}
                  placeholder="Enter your password"
                  disabled={loginMutation.isPending}
                  aria-invalid={!!errors.password}
                  autoComplete="current-password"
                  {...register("password")}
                />
                <InputGroupAddon align="inline-end">
                  <InputGroupButton
                    type="button"
                    size="icon-xs"
                    onClick={() => setShowPassword((prev) => !prev)}
                    aria-label={
                      showPassword ? "Hide password" : "Show password"
                    }
                  >
                    {showPassword ? <EyeOff /> : <Eye />}
                  </InputGroupButton>
                </InputGroupAddon>
              </InputGroup>
              {errors.password?.message && (
                <FieldError errors={[{ message: errors.password.message }]} />
              )}
            </Field>
          </FieldGroup>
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
