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
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from "@/components/ui/input-group";
import { toast } from "@/components/ui/toast";
import { useAuth } from "@/hooks";
import { authMessages, authValueMessages } from "@/i18n/messages/portal";
import { getSafeRedirect } from "@/lib/auth-redirect";
import { getErrorMessage } from "@/lib/error";
import { cn } from "@/lib/utils";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation } from "@tanstack/react-query";
import { useNavigate } from "@tanstack/react-router";
import { Building2, Eye, EyeOff, Loader2 } from "lucide-react";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { FormattedMessage, useIntl } from "react-intl";
import { loginSchema, type LoginFormValues } from "./login-form.schema";

export type { LoginFormValues } from "./login-form.schema";

export interface LoginFormProps {
  redirectTo?: string;
  className?: string;
}

export function LoginForm({ redirectTo = "/", className }: LoginFormProps) {
  const intl = useIntl();
  const navigate = useNavigate();
  const auth = useAuth();
  const [showPassword, setShowPassword] = useState(false);
  const safeRedirectTo = getSafeRedirect(redirectTo) ?? "/";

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
          title: intl.formatMessage(authMessages.successTitle),
          description: intl.formatMessage(authValueMessages.welcomeBack, {
            name: data.user.fullName || data.user.email,
          }),
          type: "success",
        });
        navigate({ href: safeRedirectTo });
      } else {
        toast.add({
          title: intl.formatMessage(authMessages.failureTitle),
          description: intl.formatMessage(authMessages.invalidResponse),
          type: "error",
        });
      }
    },
    onError: (err) => {
      toast.add({
        title: intl.formatMessage(authMessages.failureTitle),
        description: getErrorMessage(
          err,
          intl.formatMessage(authMessages.invalidCredentials),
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
            <div className="flex flex-col items-center gap-2 text-center">
              <div className="flex size-10 items-center justify-center rounded-xl bg-primary/10 text-primary">
                <Building2 className="size-5" />
              </div>
              <h1 className="text-2xl font-bold tracking-tight">
                {intl.formatMessage(authMessages.loginTitle)}
              </h1>
              <p className="text-sm text-muted-foreground text-balance">
                {intl.formatMessage(authMessages.loginSubtitle)}
              </p>
            </div>

            <FieldGroup className="gap-4">
              <Field data-invalid={!!errors.email}>
                <FieldLabel htmlFor="email">
                  {intl.formatMessage(authMessages.emailLabel)}
                </FieldLabel>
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
                <FieldLabel htmlFor="password">
                  {intl.formatMessage(authMessages.passwordLabel)}
                </FieldLabel>
                <InputGroup>
                  <InputGroupInput
                    id="password"
                    type={showPassword ? "text" : "password"}
                    placeholder={intl.formatMessage(
                      authMessages.passwordPlaceholder,
                    )}
                    disabled={loginMutation.isPending}
                    aria-invalid={!!errors.password}
                    autoComplete="current-password"
                    {...register("password")}
                  />
                  <InputGroupAddon align="inline-end">
                    <InputGroupButton
                      size="icon-xs"
                      aria-label={intl.formatMessage(
                        showPassword
                          ? authMessages.hidePassword
                          : authMessages.showPassword,
                      )}
                      aria-pressed={showPassword}
                      disabled={loginMutation.isPending}
                      onClick={() => setShowPassword((visible) => !visible)}
                    >
                      {showPassword ? <EyeOff /> : <Eye />}
                    </InputGroupButton>
                  </InputGroupAddon>
                </InputGroup>
                {errors.password?.message && (
                  <FieldError errors={[{ message: errors.password.message }]} />
                )}
              </Field>

              <Button
                type="submit"
                className="w-full bg-primary font-medium text-primary-foreground hover:bg-primary/90 mt-2"
                disabled={loginMutation.isPending}
              >
                {loginMutation.isPending ? (
                  <>
                    <Loader2
                      className="animate-spin"
                      data-icon="inline-start"
                    />
                    {intl.formatMessage(authMessages.submitting)}
                  </>
                ) : (
                  intl.formatMessage(authMessages.submit)
                )}
              </Button>
            </FieldGroup>
          </form>

          {/* Right Column: Architectural Image (Unsplash: Luke van Zyl koH7IVuwRLw) */}
          <div className="relative hidden md:block bg-muted overflow-hidden">
            <img
              src="/auth-bg.jpg"
              alt={intl.formatMessage(authMessages.imageAlt)}
              className="absolute inset-0 h-full w-full object-cover grayscale contrast-105"
            />
            <div className="absolute inset-0 bg-gradient-to-t from-black/80 via-black/25 to-black/10" />
            <div className="relative z-10 flex h-full flex-col justify-between p-8 text-white">
              <div className="flex items-center gap-2 font-semibold tracking-wide text-sm">
                <Building2 className="size-4" />
                <span>KostFinder</span>
              </div>
              <div className="space-y-1">
                <p className="text-sm font-medium leading-relaxed text-neutral-100">
                  &ldquo;{intl.formatMessage(authMessages.imageQuote)}&rdquo;
                </p>
                <p className="text-xs text-neutral-400">
                  {intl.formatMessage(authMessages.imageCaption)}
                </p>
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      <p className="text-balance text-center text-xs text-muted-foreground">
        <FormattedMessage
          {...authValueMessages.legalNotice}
          values={{
            terms: (chunks) => (
              <a
                href="#"
                onClick={(e) => e.preventDefault()}
                className="underline underline-offset-4 hover:text-primary"
              >
                {chunks}
              </a>
            ),
            privacy: (chunks) => (
              <a
                href="#"
                onClick={(e) => e.preventDefault()}
                className="underline underline-offset-4 hover:text-primary"
              >
                {chunks}
              </a>
            ),
          }}
        />
      </p>
    </div>
  );
}
