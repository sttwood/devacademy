import type { Metadata } from "next";
import "./globals.css";
export const metadata: Metadata = {
  title: "DevAcademy — Your engineering workspace",
  description: "พื้นที่ฝึก Software Engineering แบบ local-first",
};
export default function RootLayout({
  children,
}: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="th">
      <body>{children}</body>
    </html>
  );
}
