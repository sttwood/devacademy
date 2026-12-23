import Link from "next/link";
export default function NotFound() {
  return (
    <main className="route-state">
      <h1>ยังไม่มีหน้านี้ใน Foundation</h1>
      <Link href="/">กลับไปภาพรวม</Link>
    </main>
  );
}
