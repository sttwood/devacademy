# Performance rules

- วัดกับเครื่องผู้เรียนก่อนปรับแต่ง; เก็บ baseline และขนาด synthetic dataset
- Native web/API เป็น baseline; SQL/runner/MQTT เป็น opt-in profile และเปิดตาม RAM ที่ว่างจริง
- Phase 00-R1: free RAM ต่ำเป็น resource risk ไม่ใช่ automatic Phase 01 blocker; planned 4 GiB free เป็น measurement guideline ไม่ใช่ hard startup/install gate ใช้ native services และตรวจ workload จริงก่อนปรับแผน
- ไม่เปลี่ยน Docker Desktop resource allocation หรือปิดโปรแกรมอื่นแทนผู้ใช้
- SQLite ใช้ short transactions, foreign keys, WAL เมื่อทดสอบแล้ว และ bounded busy timeout; หลีกเลี่ยง concurrent background writers
- Pagination ต้องมี stable ordering และขนาดสูงสุด; ป้องกัน N+1 และตรวจ query plans ของรายการสำคัญ
- จำกัด runner concurrency เริ่มต้น 1, SQL query duration/results และ log/output bytes
- Lazy load Monaco, React Flow, ECharts และ visualizers เมื่อมีบทเรียนใช้งาน; ไม่รวมทุก lab ในหน้า dashboard
- ตั้งขนาด image, semantic HTML, keyboard support; วัด LCP/INP/CLS ด้วยข้อมูลและเงื่อนไขที่บันทึกไว้
- Target เพื่อวางแผน: local API p95 <300 ms บน seed 1,000 attempts; dashboard interaction พร้อมภายใน 2.5 s หลัง warm start; ต้องสร้าง baseline จริงภายหลัง
- อ่าน budgets และข้อจำกัดเครื่องที่ `docs/environment/environment-audit.md`
