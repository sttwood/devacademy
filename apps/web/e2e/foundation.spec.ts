import { test, expect } from "@playwright/test";
import { mkdir } from "node:fs/promises";
import path from "node:path";
test("should navigate and switch themes when the local foundation is running", async ({
  page,
}, testInfo) => {
  await page.goto("/");
  await expect(page.getByText("API พร้อมทำงาน")).toBeVisible();
  await expect(page.getByText("ยังไม่มีข้อมูลการเรียนรู้")).toBeVisible();
  if (testInfo.project.name === "mobile")
    await page.getByRole("button", { name: "เปิดเมนู", exact: true }).click();
  await expect(page.getByRole("button", { name: /Roadmap/ })).toBeDisabled();
  if (testInfo.project.name === "mobile")
    await page.getByRole("button", { name: "ปิดเมนู", exact: true }).click();
  await page.getByRole("button", { name: "เปลี่ยนเป็นธีมมืด" }).click();
  await expect(page.locator("html")).toHaveAttribute("data-theme", "dark");
  const screenshots = path.resolve("../../assets/screenshots/phase01");
  await mkdir(screenshots, { recursive: true });
  await page.screenshot({
    path: path.join(screenshots, `${testInfo.project.name}-dark.png`),
    fullPage: true,
  });
  await page.getByRole("button", { name: "เปลี่ยนเป็นธีมสว่าง" }).click();
  await page.screenshot({
    path: path.join(screenshots, `${testInfo.project.name}-light.png`),
    fullPage: true,
  });
  expect(
    await page.evaluate(
      () => document.documentElement.scrollWidth <= window.innerWidth,
    ),
  ).toBe(true);
  await page.getByRole("link", { name: /เตรียมพื้นที่เรียนรู้/ }).click();
  await expect(page.getByLabel("รหัสเชื่อมต่อ")).toBeVisible();
  await page.getByLabel("รหัสเชื่อมต่อ").fill("synthetic-invalid-code");
  await page.getByRole("button", { name: "เชื่อมต่อเครื่องนี้" }).click();
  await expect(
    page.getByRole("alert").filter({ hasText: "เชื่อมต่อไม่สำเร็จ" }),
  ).toBeVisible();
});
test("should focus the skip link when keyboard navigation begins", async ({
  page,
}) => {
  await page.goto("/");
  await expect(page.getByText("API พร้อมทำงาน")).toBeVisible();
  await page.keyboard.press("Tab");
  await expect(page.getByRole("link", { name: "ข้ามไปเนื้อหา" })).toBeFocused();
  await page.keyboard.press("Enter");
  await expect(page.locator("#main-content")).toBeFocused();
});
test("should hide collapsed mobile navigation from keyboard users", async ({
  page,
}, testInfo) => {
  test.skip(testInfo.project.name !== "mobile", "Mobile drawer behavior.");
  await page.goto("/");
  await expect(
    page.getByRole("link", { name: "DevAcademy หน้าหลัก" }),
  ).not.toBeVisible();
  await page.getByRole("button", { name: "เปิดเมนู" }).click();
  await expect(
    page.getByRole("link", { name: "DevAcademy หน้าหลัก" }),
  ).toBeFocused();
  await page.getByRole("button", { name: "ปิดเมนู", exact: true }).click();
  await expect(page.getByRole("button", { name: "เปิดเมนู" })).toBeFocused();
});
test("should pair and persist a theme when a valid one-time code is supplied", async ({
  page,
}, testInfo) => {
  test.skip(
    testInfo.project.name !== "desktop",
    "A pairing code is consumed once per launch.",
  );
  const code = process.env.DEVACADEMY_TEST_PAIRING_CODE;
  if (!code)
    throw new Error(
      "Start project-owned services using start.ps1 -Quiet in the same test process.",
    );
  await page.goto("/settings");
  await page.getByLabel("รหัสเชื่อมต่อ").fill(code);
  await page.getByRole("button", { name: "เชื่อมต่อเครื่องนี้" }).click();
  await expect(page.getByText("เชื่อมต่อแล้ว · Local session")).toBeVisible();
  await page.getByLabel("ธีมของ workspace").selectOption("dark");
  await expect(page.getByRole("status")).toContainText("บันทึกธีมลง SQLite แล้ว");
  await page.reload();
  await expect(page.locator("html")).toHaveAttribute("data-theme", "dark");
  await page.getByRole("button", { name: "ยกเลิกการเชื่อมต่อ" }).click();
  await expect(page.getByLabel("รหัสเชื่อมต่อ")).toBeVisible();
});
