"use client";
import { useCallback, useEffect, useState, type FormEvent } from "react";
import Link from "next/link";
import {
  ArrowUpRight,
  BookOpen,
  Braces,
  Check,
  ChevronRight,
  Code2,
  Command,
  Database,
  FlaskConical,
  FolderGit2,
  Home,
  Layers3,
  LockKeyhole,
  Menu,
  Moon,
  RotateCw,
  Settings2,
  ShieldCheck,
  Sparkles,
  Sun,
  Terminal,
  X,
} from "lucide-react";
import { Button } from "@/components/ui/button";

type Theme = "light" | "dark" | "system";
type Session = { csrfToken: string; profileId: string; theme: Theme };
type Capability = { id: string; state: string; reason: string };
type Foundation = {
  status: string;
  database: string;
  capabilities: Capability[];
};
function isSession(value: unknown): value is Session {
  if (!value || typeof value !== "object") return false;
  return (
    "csrfToken" in value &&
    typeof value.csrfToken === "string" &&
    "profileId" in value &&
    typeof value.profileId === "string" &&
    "theme" in value &&
    ["light", "dark", "system"].includes(String(value.theme))
  );
}
function isFoundation(value: unknown): value is Foundation {
  if (
    !value ||
    typeof value !== "object" ||
    !("status" in value) ||
    typeof value.status !== "string" ||
    !("database" in value) ||
    typeof value.database !== "string" ||
    !("capabilities" in value) ||
    !Array.isArray(value.capabilities)
  )
    return false;
  return value.capabilities.every(
    (item: unknown) =>
      !!item &&
      typeof item === "object" &&
      "id" in item &&
      typeof item.id === "string" &&
      "state" in item &&
      typeof item.state === "string" &&
      "reason" in item &&
      typeof item.reason === "string",
  );
}

export function FoundationApp({
  section,
}: {
  section: "overview" | "settings";
}) {
  const [theme, setTheme] = useState<Theme>("light");
  const [menuOpen, setMenuOpen] = useState(false);
  const [health, setHealth] = useState<"loading" | "ready" | "error">(
    "loading",
  );
  const [session, setSession] = useState<Session | null>(null);
  const [foundation, setFoundation] = useState<Foundation | null>(null);
  const [code, setCode] = useState("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    if (menuOpen) document.querySelector<HTMLAnchorElement>(".brand")?.focus();
  }, [menuOpen]);
  function closeMenu() {
    setMenuOpen(false);
    document.querySelector<HTMLButtonElement>('[aria-label="เปิดเมนู"]')?.focus();
  }

  const loadFoundation = useCallback(async () => {
    const response = await fetch("/api/v1/foundation", { cache: "no-store" });
    if (!response.ok) throw new Error("Foundation unavailable");
    const body: unknown = await response.json();
    if (!isFoundation(body)) throw new Error("Invalid foundation response");
    setFoundation(body);
  }, []);
  const refresh = useCallback(async () => {
    try {
      const response = await fetch("/api/v1/health/live", {
        cache: "no-store",
      });
      if (!response.ok) throw new Error("Local API unavailable");
      const body: unknown = await response.json();
      if (
        !body ||
        typeof body !== "object" ||
        !("status" in body) ||
        body.status !== "ok"
      )
        throw new Error("Invalid health response");
      setHealth("ready");
      const current = await fetch("/api/v1/session", { cache: "no-store" });
      if (current.status === 401) {
        setSession(null);
        setFoundation(null);
        return;
      }
      if (!current.ok) throw new Error("Session unavailable");
      const currentBody: unknown = await current.json();
      if (!isSession(currentBody)) throw new Error("Invalid session");
      setSession(currentBody);
      setTheme(currentBody.theme);
      await loadFoundation();
    } catch {
      setHealth("error");
      setFoundation(null);
    }
  }, [loadFoundation]);
  useEffect(() => {
    // Defer initial discovery so effects do not synchronously cascade renders.
    queueMicrotask(() => void refresh());
  }, [refresh]);
  useEffect(() => {
    const query = window.matchMedia?.("(prefers-color-scheme: dark)");
    const apply = () => {
      document.documentElement.dataset.theme =
        theme === "system" ? (query?.matches ? "dark" : "light") : theme;
    };
    apply();
    query?.addEventListener("change", apply);
    return () => query?.removeEventListener("change", apply);
  }, [theme]);

  async function changeTheme(next: Theme) {
    setTheme(next);
    setError("");
    setNotice("");
    if (!session) {
      setNotice("เปลี่ยนธีมในหน้านี้แล้ว · เชื่อมต่อเพื่อบันทึกลง SQLite");
      return;
    }
    try {
      const response = await fetch("/api/v1/settings/theme", {
        method: "PUT",
        headers: {
          "content-type": "application/json",
          "X-CSRF-Token": session.csrfToken,
        },
        body: JSON.stringify({ theme: next }),
      });
      if (!response.ok) throw new Error("Save failed");
      setNotice("บันทึกธีมลง SQLite แล้ว");
    } catch {
      setError("บันทึกธีมไม่สำเร็จ การเปลี่ยนแปลงยังอยู่เฉพาะหน้านี้");
    }
  }
  async function pair(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const response = await fetch("/api/v1/session/pair", {
        method: "POST",
        headers: { "content-type": "application/json" },
        body: JSON.stringify({ code }),
      });
      if (!response.ok) throw new Error("Pairing rejected");
      const body: unknown = await response.json();
      if (!isSession(body)) throw new Error("Invalid session");
      setSession(body);
      setTheme(body.theme);
      setCode("");
      await loadFoundation();
      setNotice("เชื่อมต่อสำเร็จ · session นี้ใช้ได้เฉพาะเครื่องนี้");
    } catch {
      setError("เชื่อมต่อไม่สำเร็จ ตรวจสอบรหัสและสถานะ Local API แล้วลองอีกครั้ง");
    } finally {
      setBusy(false);
    }
  }
  async function logout() {
    if (!session) return;
    try {
      const response = await fetch("/api/v1/session", {
        method: "DELETE",
        headers: {
          "content-type": "application/json",
          "X-CSRF-Token": session.csrfToken,
        },
        body: "{}",
      });
      if (!response.ok) throw new Error("Logout failed");
      setSession(null);
      setFoundation(null);
      setNotice("ยกเลิกการเชื่อมต่อแล้ว");
    } catch {
      setError("ยกเลิกการเชื่อมต่อไม่สำเร็จ กรุณาลองอีกครั้ง");
    }
  }
  const pending = [
    { icon: BookOpen, label: "Roadmap" },
    { icon: Code2, label: "Coding Lab" },
    { icon: FlaskConical, label: "Debugging Lab" },
    { icon: Database, label: "SQL Playground" },
    { icon: FolderGit2, label: "Portfolio" },
  ];
  return (
    <div className="app-frame">
      <a className="skip-link" href="#main-content">
        ข้ามไปเนื้อหา
      </a>
      <aside
        className={`sidebar ${menuOpen ? "sidebar-open" : ""}`}
        aria-label="เมนูหลัก"
      >
        <Link className="brand" href="/" aria-label="DevAcademy หน้าหลัก">
          <span className="brand-mark">
            <Braces size={24} />
          </span>
          <span>
            DevAcademy<small>YOUR ENGINEERING WORKSPACE</small>
          </span>
        </Link>
        <Button
          variant="ghost"
          className="mobile-close"
          aria-label="ปิดเมนู"
          onClick={closeMenu}
        >
          <X size={20} />
        </Button>
        <div className="workspace-tag">
          <span className="dot" /> Personal workspace <LockKeyhole size={12} />
        </div>
        <nav aria-label="นำทาง">
          <p className="nav-label">WORKSPACE</p>
          <Link
            className={`nav-item ${section === "overview" ? "active" : ""}`}
            aria-current={section === "overview" ? "page" : undefined}
            href="/"
          >
            <Home size={18} />
            ภาพรวม<span className="nav-shortcut">01</span>
          </Link>
          <p className="nav-label nav-group">LEARN & PRACTICE</p>
          {pending.map(({ icon: Icon, label }) => (
            <button
              className="nav-item planned"
              type="button"
              disabled
              key={label}
              title="Planned · ยังไม่เปิดใช้งาน"
            >
              <Icon size={18} />
              <span>{label}</span>
              <small>Planned</small>
            </button>
          ))}
          <p className="nav-label nav-group">PREFERENCES</p>
          <Link
            className={`nav-item ${section === "settings" ? "active" : ""}`}
            aria-current={section === "settings" ? "page" : undefined}
            href="/settings"
          >
            <Settings2 size={18} />
            ตั้งค่าและสถานะระบบ
          </Link>
        </nav>
        <div className="sidebar-bottom">
          <ShieldCheck size={19} />
          <div>
            Local-first. Yours.<small>ข้อมูลอยู่ในเครื่องของคุณ</small>
          </div>
        </div>
      </aside>
      <div className="main-frame">
        <header className="topbar">
          <div className="breadcrumb">
            <Button
              variant="ghost"
              className="mobile-toggle"
              aria-expanded={menuOpen}
              aria-label="เปิดเมนู"
              onClick={() => setMenuOpen(!menuOpen)}
            >
              <Menu size={20} />
            </Button>
            <span>Workspace</span>
            <ChevronRight size={13} />
            <strong>{section === "overview" ? "Overview" : "Settings"}</strong>
          </div>
          <div className="topbar-actions">
            <span className="local-badge">
              <span className="dot" /> LOCAL
            </span>
            <Button
              variant="ghost"
              aria-label={theme === "dark" ? "เปลี่ยนเป็นธีมสว่าง" : "เปลี่ยนเป็นธีมมืด"}
              onClick={() =>
                void changeTheme(theme === "dark" ? "light" : "dark")
              }
            >
              {theme === "dark" ? <Sun size={18} /> : <Moon size={18} />}
            </Button>
            <span className="avatar" aria-label="Personal workspace">
              DA
            </span>
          </div>
        </header>
        <main id="main-content" tabIndex={-1}>
          <div className="page-heading">
            <div>
              <p className="eyebrow">BUILD YOUR FOUNDATION</p>
              <h1>
                {section === "overview" ? "พื้นที่เติบโตของคุณ" : "ตั้งค่าและสถานะระบบ"}
              </h1>
              <p className="muted">
                {section === "overview"
                  ? "ฝึกคิด ลงมือเขียน และเก็บหลักฐานความเข้าใจ — ทีละขั้น"
                  : "จัดการธีมและการเชื่อมต่อกับเครื่องของคุณ"}
              </p>
            </div>
            <span className="phase-label">
              <Layers3 size={14} /> Phase 01 · Foundation
            </span>
          </div>
          {notice && (
            <p className="notice" role="status">
              <Check size={16} />
              {notice}
            </p>
          )}
          {error && (
            <p className="error-notice" role="alert">
              {error}
            </p>
          )}
          {section === "overview" && (
            <>
              <section className="hero">
                <div className="hero-copy">
                  <div className="hero-kicker">
                    <Sparkles size={15} /> LEARN BY BUILDING
                  </div>
                  <h2>
                    เขียนเอง เข้าใจจริง
                    <br />
                    <span>เติบโตอย่างมีหลักฐาน</span>
                  </h2>
                  <p>
                    ไม่ใช่แค่อ่านให้จบ แต่ฝึกแก้ปัญหา Debug และอธิบายสิ่งที่คุณสร้างได้ด้วยตัวเอง
                  </p>
                  <Link className="button button-primary" href="/settings">
                    เตรียมพื้นที่เรียนรู้ <ArrowUpRight size={16} />
                  </Link>
                  <small>Foundation พร้อมตรวจสอบ · บทเรียนจะมาใน Phase 02</small>
                </div>
                <div className="hero-art" aria-hidden="true">
                  <div className="code-window">
                    <div className="code-title">
                      <span /> <span /> <span />
                      <em>your-next-step.cs</em>
                    </div>
                    <div className="code-lines">
                      <p>
                        <span>01</span>
                        <b>{"// Build. Understand. Repeat."}</b>
                      </p>
                      <p>
                        <span>02</span>var growth = new Journey();
                      </p>
                      <p>
                        <span>03</span>growth.StartWith(
                        <i>&quot;fundamentals&quot;</i>);
                      </p>
                      <p>
                        <span>04</span>
                      </p>
                      <p>
                        <span>05</span>
                        <b>{"// Your evidence belongs to you."}</b>
                      </p>
                      <p>
                        <span>06</span>
                        <i>LocalFirst</i> = true;
                      </p>
                    </div>
                  </div>
                  <div className="art-note">
                    <ShieldCheck size={18} /> No cloud required
                  </div>
                </div>
              </section>
              <div className="content-grid">
                <section className="panel learning-panel">
                  <div className="panel-heading">
                    <div>
                      <p className="eyebrow">YOUR LEARNING</p>
                      <h2>เริ่มต้นอย่างมีทิศทาง</h2>
                    </div>
                    <BookOpen size={21} />
                  </div>
                  <div className="empty-state">
                    <span className="empty-icon">
                      <BookOpen size={29} />
                    </span>
                    <h3>ยังไม่มีข้อมูลการเรียนรู้</h3>
                    <p>
                      Day 00 จะช่วยค้นหาจุดแข็งและช่องว่าง
                      <br />
                      ยังไม่เปิดใช้งานใน Foundation phase
                    </p>
                    <span className="subtle-pill">Planned · Phase 02</span>
                  </div>
                  <div className="panel-foot">
                    ความก้าวหน้าจะมาจากหลักฐานการฝึกจริง ไม่ใช่การเปิดอ่าน
                  </div>
                </section>
                <section className="panel approach">
                  <p className="eyebrow">THE WAY YOU LEARN</p>
                  <h2>พื้นฐานที่พาคุณไปต่อ</h2>
                  {[
                    {
                      icon: Terminal,
                      title: "Practice-first",
                      text: "เขียนโค้ด แก้บั๊ก และทดสอบพฤติกรรมจริง",
                    },
                    {
                      icon: ShieldCheck,
                      title: "Evidence over completion",
                      text: "วัดความเข้าใจ แยกจากการอ่านบทเรียนจบ",
                    },
                    {
                      icon: FolderGit2,
                      title: "Built for your portfolio",
                      text: "เตรียมทักษะเพื่อสร้าง FactoryPulse ด้วยตัวเอง",
                    },
                  ].map(({ icon: Icon, title, text }) => (
                    <div className="principle" key={title}>
                      <span>
                        <Icon size={19} />
                      </span>
                      <div>
                        <h3>{title}</h3>
                        <p>{text}</p>
                      </div>
                    </div>
                  ))}
                </section>
              </div>
            </>
          )}
          <section className="panel system-panel">
            <div className="panel-heading">
              <div>
                <p className="eyebrow">NATIVE WORKSPACE</p>
                <h2>สถานะ Local API</h2>
              </div>
              <Button
                variant="outline"
                onClick={() => {
                  setHealth("loading");
                  void refresh();
                }}
                disabled={health === "loading"}
                aria-label="ตรวจสถานะอีกครั้ง"
              >
                <RotateCw size={15} /> ตรวจอีกครั้ง
              </Button>
            </div>
            <div
              className="system-summary"
              aria-live="polite"
              aria-busy={health === "loading"}
            >
              <span className={`status-dot ${health}`} />
              <strong>
                {health === "loading"
                  ? "กำลังตรวจสอบ Local API…"
                  : health === "ready"
                    ? "API พร้อมทำงาน"
                    : "ยังเชื่อมต่อ Local API ไม่ได้"}
              </strong>
              <span className="muted">
                {foundation
                  ? "SQLite · เชื่อมต่อ session แล้ว"
                  : "เชื่อมต่อ session เพื่อดูสถานะฐานข้อมูล"}
              </span>
            </div>
            {section === "settings" && (
              <div className="settings-body">
                <div>
                  <h3>เชื่อมต่อ workspace</h3>
                  <p className="muted">
                    ใช้รหัสครั้งเดียวจาก terminal ที่เริ่ม DevAcademy รหัสไม่ถูกเก็บใน
                    browser storage
                  </p>
                  {session ? (
                    <div>
                      <p className="session-ok">
                        <ShieldCheck size={18} /> เชื่อมต่อแล้ว · Local session
                      </p>
                      <Button variant="outline" onClick={() => void logout()}>
                        ยกเลิกการเชื่อมต่อ
                      </Button>
                    </div>
                  ) : (
                    <form onSubmit={(event) => void pair(event)}>
                      <label htmlFor="pair-code">รหัสเชื่อมต่อ</label>
                      <div className="pair-row">
                        <input
                          id="pair-code"
                          type="password"
                          autoComplete="off"
                          value={code}
                          maxLength={256}
                          onChange={(event) => setCode(event.target.value)}
                          required
                        />
                        <Button type="submit" disabled={busy}>
                          {busy ? "กำลังเชื่อมต่อ…" : "เชื่อมต่อเครื่องนี้"}
                        </Button>
                      </div>
                    </form>
                  )}
                </div>
                <div>
                  <h3>การแสดงผล</h3>
                  <label htmlFor="theme">ธีมของ workspace</label>
                  <select
                    id="theme"
                    value={theme}
                    onChange={(event) =>
                      void changeTheme(event.target.value as Theme)
                    }
                  >
                    <option value="light">Light · สว่าง</option>
                    <option value="dark">Dark · มืด</option>
                    <option value="system">ตามระบบ</option>
                  </select>
                  <p className="muted">
                    เมื่อเชื่อมต่อแล้ว การเปลี่ยนธีมจะบันทึกใน SQLite
                  </p>
                </div>
              </div>
            )}
            <div className="capabilities">
              {(
                foundation?.capabilities ?? [
                  {
                    id: "sql-lab",
                    state: "disabled",
                    reason: "Planned · Phase 04",
                  },
                  {
                    id: "runner",
                    state: "disabled",
                    reason: "Planned · Phase 03",
                  },
                  {
                    id: "mqtt-lab",
                    state: "disabled",
                    reason: "Optional · ยังไม่เปิดใช้งาน",
                  },
                ]
              ).map((item) => (
                <div key={item.id}>
                  <span>
                    <LockKeyhole size={14} />
                    {item.id}
                  </span>
                  <small>
                    {item.state === "disabled" ? "Disabled" : item.state}
                  </small>
                  <p>{item.reason}</p>
                </div>
              ))}
            </div>
          </section>
          <footer className="page-footer">
            <span>
              <Command size={13} /> DevAcademy · Personal learning environment
            </span>
            <span>Local-first / Practice-first / AI-independent</span>
          </footer>
        </main>
      </div>
    </div>
  );
}
