import { describe, expect, it } from "vitest";
import { kostsSearchSchema, manageKostsSearchSchema } from "./route-search";

describe("kostsSearchSchema", () => {
  it("accepts an empty search object", () => {
    expect(kostsSearchSchema.parse({})).toEqual({});
  });

  it("trims the search term and drops blank values", () => {
    expect(kostsSearchSchema.parse({ search: "  argomulyo  " }).search).toBe(
      "argomulyo",
    );
    expect(kostsSearchSchema.parse({ search: "   " }).search).toBeUndefined();
  });

  it("keeps valid filters", () => {
    const parsed = kostsSearchSchema.parse({
      kostId: "kost-1",
      tab: "reviews",
      officeId: "office-1",
      type: "Female",
      facilities: "1,2,3",
      sortBy: "price",
      sortDirection: "desc",
    });

    expect(parsed).toEqual({
      kostId: "kost-1",
      tab: "reviews",
      officeId: "office-1",
      type: "Female",
      facilities: "1,2,3",
      sortBy: "price",
      sortDirection: "desc",
    });
  });

  it("coerces numeric price and distance params", () => {
    const parsed = kostsSearchSchema.parse({
      minPrice: "1000000",
      maxPrice: "2500000",
      maxDistance: "3000",
    });

    expect(parsed.minPrice).toBe(1_000_000);
    expect(parsed.maxPrice).toBe(2_500_000);
    expect(parsed.maxDistance).toBe(3000);
  });

  it("drops numeric params that are not numbers", () => {
    const parsed = kostsSearchSchema.parse({ minPrice: "cheap" });

    expect(parsed.minPrice).toBeUndefined();
  });

  it("normalizes onlyAvailable from both boolean and string forms", () => {
    expect(kostsSearchSchema.parse({ onlyAvailable: true }).onlyAvailable).toBe(
      true,
    );
    expect(
      kostsSearchSchema.parse({ onlyAvailable: "true" }).onlyAvailable,
    ).toBe(true);
    expect(
      kostsSearchSchema.parse({ onlyAvailable: "false" }).onlyAvailable,
    ).toBeUndefined();
  });

  it("drops unknown enum and tab values instead of throwing", () => {
    const parsed = kostsSearchSchema.parse({
      tab: "photos",
      type: "Bogus",
      sortBy: "cheapest",
      sortDirection: "sideways",
    });

    expect(parsed.tab).toBeUndefined();
    expect(parsed.type).toBeUndefined();
    expect(parsed.sortBy).toBeUndefined();
    expect(parsed.sortDirection).toBeUndefined();
  });
});

describe("manageKostsSearchSchema", () => {
  it("trims the search term", () => {
    expect(
      manageKostsSearchSchema.parse({ search: "  kost melati " }).search,
    ).toBe("kost melati");
    expect(manageKostsSearchSchema.parse({ search: "  " }).search).toBeUndefined();
  });

  it('treats "All" as no filter', () => {
    const parsed = manageKostsSearchSchema.parse({
      status: "All",
      type: "All",
      assigned: "All",
    });

    expect(parsed.status).toBeUndefined();
    expect(parsed.type).toBeUndefined();
    expect(parsed.assigned).toBeUndefined();
  });

  it("keeps concrete filter values", () => {
    const parsed = manageKostsSearchSchema.parse({
      status: "Public",
      type: "Male",
      assigned: "Unassigned",
      view: "grid",
    });

    expect(parsed).toEqual({
      status: "Public",
      type: "Male",
      assigned: "Unassigned",
      view: "grid",
    });
  });

  it("only keeps page numbers above one", () => {
    expect(manageKostsSearchSchema.parse({ page: 2 }).page).toBe(2);
    expect(manageKostsSearchSchema.parse({ page: 1 }).page).toBeUndefined();
    expect(manageKostsSearchSchema.parse({ page: "2" }).page).toBeUndefined();
  });

  it("drops the default page size but keeps custom sizes", () => {
    expect(manageKostsSearchSchema.parse({ pageSize: 10 }).pageSize).toBeUndefined();
    expect(manageKostsSearchSchema.parse({ pageSize: 25 }).pageSize).toBe(25);
  });

  it("treats the table view as the default layout", () => {
    expect(manageKostsSearchSchema.parse({ view: "table" }).view).toBeUndefined();
  });
});
