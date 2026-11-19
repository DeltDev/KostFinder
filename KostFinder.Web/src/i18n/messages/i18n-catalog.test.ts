import { existsSync, readdirSync, readFileSync } from "node:fs";
import { join } from "node:path";
import IntlMessageFormat from "intl-messageformat";
import { describe, expect, it } from "vitest";

const messagesDir = "src/i18n/messages";
const en = JSON.parse(
  readFileSync(join(messagesDir, "en.json"), "utf8"),
) as Record<string, string>;

function collectSourceIds(): string[] {
  const ids: string[] = [];
  const modules = readdirSync(messagesDir).filter(
    (file) => file.endsWith(".ts") && !file.endsWith(".test.ts"),
  );

  for (const file of modules) {
    const source = readFileSync(join(messagesDir, file), "utf8");
    for (const match of source.matchAll(/\bid:\s*"([^"]+)"/g)) {
      ids.push(match[1]);
    }
  }

  return ids;
}

describe("i18n catalog", () => {
  it("has valid ICU syntax for every English message", () => {
    for (const [id, message] of Object.entries(en)) {
      expect(() => new IntlMessageFormat(message, "en"), id).not.toThrow();
    }
  });

  it("has an English translation for every declared message id", () => {
    const missing = collectSourceIds().filter((id) => !(id in en));
    expect(missing).toEqual([]);
  });

  it("has no English messages without a source declaration", () => {
    const declared = new Set(collectSourceIds());
    const orphaned = Object.keys(en).filter((id) => !declared.has(id));
    expect(orphaned).toEqual([]);
  });

  it("has no duplicate message ids across modules", () => {
    const ids = collectSourceIds();
    const duplicates = ids.filter((id, index) => ids.indexOf(id) !== index);
    expect([...new Set(duplicates)]).toEqual([]);
  });
});
