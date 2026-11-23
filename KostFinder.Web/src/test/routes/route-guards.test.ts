import { useAuth } from "@/hooks";
import { Route as AdminRoute } from "@/routes/_authenticated/_admin";
import { Route as HrRoute } from "@/routes/_authenticated/_hr";
import { Route as ManageRoute } from "@/routes/_authenticated/_manage";
import { Route as AuthenticatedRoute } from "@/routes/_authenticated";
import { Route as DashboardRoute } from "@/routes/_authenticated/dashboard";
import { Route as LoginRoute } from "@/routes/auth/login";
import { isRedirect } from "@tanstack/react-router";
import { beforeEach, describe, expect, it } from "vitest";

interface RouteWithGuard {
  options: {
    beforeLoad?: unknown;
  };
}

interface GuardLocation {
  pathname: string;
  searchStr: string;
  search?: Record<string, unknown>;
}

const guestLocation: GuardLocation = {
  pathname: "/manage/kosts",
  searchStr: "",
  search: {},
};

type RedirectOptions = {
  to?: string;
  href?: string;
  search?: { redirect?: string };
};

/**
 * Runs a route's beforeLoad guard and returns its redirect options, or null
 * when the guard lets the navigation through.
 *
 * `throw redirect(...)` throws a Response carrying its options, so the check
 * must use `isRedirect` instead of `toThrow`.
 */
function redirectResult(
  route: RouteWithGuard,
  location: GuardLocation = guestLocation,
): RedirectOptions | null {
  const beforeLoad = route.options.beforeLoad;
  const guard = (
    Array.isArray(beforeLoad) ? beforeLoad[0] : beforeLoad
  ) as
    | ((options: {
        location: GuardLocation;
        search: Record<string, unknown>;
      }) => void)
    | undefined;

  if (!guard) {
    throw new Error("Route has no beforeLoad guard");
  }

  try {
    guard({ location, search: location.search ?? {} });
    return null;
  } catch (error) {
    if (!isRedirect(error)) throw error;
    return error.options as RedirectOptions;
  }
}

function redirectTarget(
  route: RouteWithGuard,
  location?: GuardLocation,
): string | null {
  return redirectResult(route, location)?.to ?? null;
}

function redirectSearch(
  route: RouteWithGuard,
  location?: GuardLocation,
): string | null {
  return redirectResult(route, location)?.search?.redirect ?? null;
}

function signIn(roles?: Array<string> | null) {
  useAuth.setState({
    token: "test-access-token",
    user: {
      id: "user-1",
      email: "user@example.com",
      fullName: "Test User",
      roles,
    },
    isAuthenticated: true,
    isLoading: false,
  });
}

function signOut() {
  useAuth.setState({
    token: null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  });
}

beforeEach(() => {
  signOut();
});

describe("_authenticated route guard", () => {
  it("redirects unauthenticated visitors to the login page", () => {
    expect(redirectTarget(AuthenticatedRoute)).toBe("/auth/login");
  });

  it("adds the current path as the login redirect param", () => {
    expect(redirectSearch(AuthenticatedRoute)).toBe("/manage/kosts");
  });

  it("preserves the current query string in the redirect param", () => {
    const location = {
      pathname: "/manage/kosts",
      searchStr: "?status=Public",
      search: {},
    };

    expect(redirectSearch(AuthenticatedRoute, location)).toBe(
      "/manage/kosts?status=Public",
    );
  });

  it("allows authenticated visitors through", () => {
    signIn(["User"]);

    expect(redirectTarget(AuthenticatedRoute)).toBeNull();
  });

  it("only checks the isAuthenticated flag, not the stored token", () => {
    // Current behavior: the guard trusts the flag alone.
    useAuth.setState({
      token: null,
      user: null,
      isAuthenticated: true,
    });

    expect(redirectTarget(AuthenticatedRoute)).toBeNull();
  });
});

describe("login route guard", () => {
  it("redirects authenticated visitors to the dashboard root", () => {
    signIn(["User"]);

    expect(redirectTarget(LoginRoute)).toBe("/");
  });

  it("sends already authenticated visitors to the redirect target", () => {
    signIn(["User"]);
    const location = {
      pathname: "/auth/login",
      searchStr: "?redirect=%2Fmanage%2Fkosts",
      search: { redirect: "/manage/kosts" },
    };

    expect(redirectResult(LoginRoute, location)?.href).toBe("/manage/kosts");
  });

  it("ignores unsafe redirect targets for authenticated visitors", () => {
    signIn(["User"]);
    const location = {
      pathname: "/auth/login",
      searchStr: "",
      search: { redirect: "https://evil.example" },
    };

    expect(redirectTarget(LoginRoute, location)).toBe("/");
  });

  it("allows guests to see the login page", () => {
    expect(redirectTarget(LoginRoute)).toBeNull();
  });
});

describe("_admin route guard", () => {
  it("redirects unauthenticated visitors to login even with an admin role", () => {
    useAuth.setState({
      token: null,
      user: { id: "user-1", roles: ["Admin"] },
      isAuthenticated: false,
    });

    expect(redirectTarget(AdminRoute)).toBe("/auth/login");
  });

  it("allows the admin role regardless of casing", () => {
    for (const role of ["Admin", "admin", "ADMIN"]) {
      signIn([role]);

      expect(redirectTarget(AdminRoute), `role ${role}`).toBeNull();
    }
  });

  it("allows an admin role among other roles", () => {
    signIn(["HumanResources", "Admin"]);

    expect(redirectTarget(AdminRoute)).toBeNull();
  });

  it("denies a missing or empty roles list", () => {
    // Missing or empty roles never grant access to role-gated routes.
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(AdminRoute)).toBe("/dashboard");
    }
  });

  it("denies an authenticated visitor without a user object", () => {
    useAuth.setState({
      token: "test-access-token",
      user: null,
      isAuthenticated: true,
    });

    expect(redirectTarget(AdminRoute)).toBe("/dashboard");
  });

  it("redirects non-admin roles to the dashboard", () => {
    for (const roles of [["User"], ["HumanResources"], ["KostOwner"]]) {
      signIn(roles);

      expect(redirectTarget(AdminRoute), `roles ${roles.join(",")}`).toBe(
        "/dashboard",
      );
    }
  });
});

describe("_manage route guard", () => {
  it("redirects unauthenticated visitors to login even with an allowed role", () => {
    useAuth.setState({
      token: null,
      user: { id: "user-1", roles: ["KostOwner"] },
      isAuthenticated: false,
    });

    expect(redirectTarget(ManageRoute)).toBe("/auth/login");
  });

  it("allows every permitted role regardless of casing", () => {
    for (const role of [
      "KostOwner",
      "kostowner",
      "KOSTOWNER",
      "HumanResources",
      "humanresources",
      "HR",
      "hr",
      "Admin",
    ]) {
      signIn([role]);

      expect(redirectTarget(ManageRoute), `role ${role}`).toBeNull();
    }
  });

  it("allows when at least one role is permitted", () => {
    signIn(["User", "Admin"]);

    expect(redirectTarget(ManageRoute)).toBeNull();
  });

  it("denies a missing or empty roles list", () => {
    // Missing or empty roles never grant access to role-gated routes.
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(ManageRoute)).toBe("/dashboard");
    }
  });

  it("redirects roles without management access to the dashboard", () => {
    for (const roles of [["User"], ["Guest"]]) {
      signIn(roles);

      expect(redirectTarget(ManageRoute), `roles ${roles.join(",")}`).toBe(
        "/dashboard",
      );
    }
  });
});

describe("_hr route guard", () => {
  it("redirects unauthenticated visitors to login even with an HR role", () => {
    useAuth.setState({
      token: null,
      user: { id: "user-1", roles: ["HumanResources"] },
      isAuthenticated: false,
    });

    expect(redirectTarget(HrRoute)).toBe("/auth/login");
  });

  it("allows HR roles regardless of casing", () => {
    for (const role of [
      "HumanResources",
      "humanresources",
      "HR",
      "hr",
    ]) {
      signIn([role]);

      expect(redirectTarget(HrRoute), `role ${role}`).toBeNull();
    }
  });

  it("denies a missing or empty roles list", () => {
    // Missing or empty roles never grant access to role-gated routes.
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(HrRoute)).toBe("/dashboard");
    }
  });

  it("redirects roles without HR access to the dashboard", () => {
    for (const roles of [["Admin"], ["KostOwner"], ["User"]]) {
      signIn(roles);

      expect(redirectTarget(HrRoute), `roles ${roles.join(",")}`).toBe(
        "/dashboard",
      );
    }
  });
});

describe("dashboard route guard", () => {
  it("redirects unauthenticated visitors to the login page", () => {
    expect(redirectTarget(DashboardRoute)).toBe("/auth/login");
  });

  it("allows every portal role regardless of casing", () => {
    for (const role of [
      "Admin",
      "HumanResources",
      "humanresources",
      "HR",
      "hr",
      "KostOwner",
      "KOSTOWNER",
    ]) {
      signIn([role]);

      expect(redirectTarget(DashboardRoute), `role ${role}`).toBeNull();
    }
  });

  it("allows when at least one portal role is present", () => {
    signIn(["User", "KostOwner"]);

    expect(redirectTarget(DashboardRoute)).toBeNull();
  });

  it("redirects regular users to the public home", () => {
    signIn(["User"]);

    expect(redirectTarget(DashboardRoute)).toBe("/");
  });

  it("denies a missing or empty roles list", () => {
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(DashboardRoute)).toBe("/");
    }
  });

  it("denies an authenticated visitor without a user object", () => {
    useAuth.setState({
      token: "test-access-token",
      user: null,
      isAuthenticated: true,
    });

    expect(redirectTarget(DashboardRoute)).toBe("/");
  });
});
