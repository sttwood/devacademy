"use client";
export default function ErrorBoundary({ reset }: { reset: () => void }) {
  return (
    <main className="route-state">
      <h1>เปิด workspace ไม่สำเร็จ</h1>
      <p role="alert">ข้อมูลยังไม่ได้เปลี่ยนแปลง ลองเปิดหน้านี้อีกครั้ง</p>
      <button onClick={reset}>ลองอีกครั้ง</button>
    </main>
  );
}
