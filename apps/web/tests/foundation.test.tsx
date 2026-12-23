import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { describe, it, expect, vi } from "vitest";
import { FoundationApp } from "@/features/foundation/foundation-app";

describe("foundation shell", () => {
  it("should move focus into navigation and back when the mobile menu is toggled", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn(async () => new Response("{}", { status: 401 })),
    );
    render(<FoundationApp section="overview" />);
    fireEvent.click(screen.getByRole("button", { name: "เปิดเมนู" }));
    await waitFor(() =>
      expect(
        screen.getByRole("link", { name: "DevAcademy หน้าหลัก" }),
      ).toHaveFocus(),
    );
    fireEvent.click(screen.getByRole("button", { name: "ปิดเมนู" }));
    expect(screen.getByRole("button", { name: "เปิดเมนู" })).toHaveFocus();
  });
  it("should show unavailable curriculum without invented progress when no session exists", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn(
        async (url: string) =>
          new Response(
            JSON.stringify(url.endsWith("live") ? { status: "ok" } : {}),
            { status: url.endsWith("live") ? 200 : 401 },
          ),
      ),
    );
    render(<FoundationApp section="overview" />);
    expect(await screen.findByText("API พร้อมทำงาน")).toBeInTheDocument();
    expect(screen.getByText("ยังไม่มีข้อมูลการเรียนรู้")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: /Roadmap/ })).toBeDisabled();
  });
  it("should preserve the pairing input and show an error when the backend rejects a code", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn(async () => new Response("{}", { status: 401 })),
    );
    render(<FoundationApp section="settings" />);
    fireEvent.change(screen.getByLabelText("รหัสเชื่อมต่อ"), {
      target: { value: "synthetic-invalid-code" },
    });
    fireEvent.click(screen.getByRole("button", { name: "เชื่อมต่อเครื่องนี้" }));
    expect(await screen.findByRole("alert")).toHaveTextContent("เชื่อมต่อไม่สำเร็จ");
    expect(screen.getByLabelText("รหัสเชื่อมต่อ")).toHaveValue(
      "synthetic-invalid-code",
    );
  });
  it("should switch the local theme when the theme control is activated", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn(async () => new Response("{}", { status: 401 })),
    );
    render(<FoundationApp section="overview" />);
    fireEvent.click(screen.getByRole("button", { name: "เปลี่ยนเป็นธีมมืด" }));
    await waitFor(() =>
      expect(document.documentElement.dataset.theme).toBe("dark"),
    );
  });
});
